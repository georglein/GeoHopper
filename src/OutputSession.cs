using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace GeoHopper
{
    /// <summary>Shared Output project lifecycle, serialized by the existing Input-port reservation.</summary>
    internal static partial class ModelBuilder
    {
        /// <summary>Tracks only the endpoint acquired through view for one immutable calculation.</summary>
        private sealed class OutputSession
        {
            internal readonly CalculationReceipt Receipt;
            internal readonly int Port;
            internal string InfoGuid;
            /// <summary>Records the endpoint before readiness checks so failed starts are not silently abandoned.</summary>
            internal OutputSession(CalculationReceipt receipt,int port) { Receipt=receipt; Port=port; }
        }
        /// <summary>Freshly read identity; never derived from the cached project filename alone.</summary>
        private sealed class OutputIdentity
        {
            internal string Guid,File,Title;
        }
        private static readonly ConcurrentDictionary<int,OutputSession> OutputSessions=new ConcurrentDictionary<int,OutputSession>();

        /// <summary>Creates a short-lived transport; disposing it does not close the native Output project.</summary>
        private static HttpClient OutputHttp(ConnectionData connection,int port)
        {
            var client=new HttpClient(new HttpClientHandler { UseProxy=false,AllowAutoRedirect=false });
            client.BaseAddress=new UriBuilder("http",connection.Host,port).Uri;
            client.Timeout=TimeSpan.FromSeconds(10);
            return client;
        }
        /// <summary>Recognizes an explicitly refused connection; timeouts/authentication errors are not proof of closure.</summary>
        private static bool ConnectionRefused(Exception error)
        {
            for(var current=error;current!=null;current=current.InnerException)
            {
                var socket=current as SocketException;
                if(socket!=null && socket.SocketErrorCode==SocketError.ConnectionRefused) return true;
            }
            return false;
        }
        /// <summary>Reads project identity; a native missing GeneralInfo or empty filename denotes no loaded project.</summary>
        private static async Task<OutputIdentity> OutputProject(HttpClient output,string password)
        {
            Dictionary<string,object> response;
            try
            {
                response=await PlaxisClient.PostAsync(output,"namedobjects",PlaxisClient.Map("namedobjects",new[]{"GeneralInfo"}),password).ConfigureAwait(false);
            }
            catch(PlaxisHttpException ex)
            {
                // Native Output keeps its server alive after closing a project and reports
                // this exact status/reason. Other 404s and authentication failures must stop.
                if(ex.StatusCode==404 && ex.Endpoint=="namedobjects" &&
                    String.Equals(ex.Reason,"No active project",StringComparison.OrdinalIgnoreCase)) return null;
                throw;
            }
            var obj=PlaxisClient.ObjectAt(PlaxisClient.ObjectAt(response,"namedobjects"),"GeneralInfo");
            object success;
            if(!obj.TryGetValue("success",out success) || !(success is bool))
                throw new InvalidOperationException("Invalid Output project identity response.");
            if(!(bool)success) return null;
            string guid=PlaxisClient.StringAt(PlaxisClient.ObjectAt(obj,"returnedobject"),"guid");
            Guid parsed;
            if(!Guid.TryParse(guid,out parsed)) throw new InvalidOperationException("Invalid Output GeneralInfo identity.");
            var filename=await Property(output,password,guid,"Filename").ConfigureAwait(false);
            if(!(filename is string)) throw new InvalidOperationException("Invalid Output filename response.");
            if(String.IsNullOrWhiteSpace((string)filename)) return null;
            return new OutputIdentity { Guid=guid,File=(string)filename,
                Title=Convert.ToString(await Property(output,password,guid,"Title").ConfigureAwait(false)) };
        }
        /// <summary>Describes identity differences without retaining project data or credentials in errors.</summary>
        private static string OutputIdentityDifference(OutputSession session,OutputIdentity identity)
        {
            if(identity==null) return "no active project";
            var differences=new List<string>();
            if(!SameFile(identity.File,session.Receipt.Build.File)) differences.Add("file path");
            if(identity.Title!=Marker(session.Receipt.Build.Model)) differences.Add("project title");
            if(session.InfoGuid!=null && !String.Equals(session.InfoGuid,identity.Guid,StringComparison.OrdinalIgnoreCase))
                differences.Add("GeneralInfo identity");
            return String.Join(", ",differences);
        }
        /// <summary>Refuses an unexpected project before reading results or issuing a close command.</summary>
        private static void CheckOutputIdentity(OutputSession session,OutputIdentity identity)
        {
            string difference=OutputIdentityDifference(session,identity);
            if(difference.Length>0)
                throw new InvalidOperationException("Output project changed or does not match the calculated model ("+difference+"). No foreign project was closed. Close the affected Output session manually before retrying.");
            session.InfoGuid=identity.Guid;
        }
        /// <summary>Writes bounded, password-redacted lifecycle diagnostics without interrupting a valid analysis if logging is unavailable.</summary>
        private static void OutputLog(CalculationReceipt receipt,ConnectionData connection,string message)
        {
            try
            {
                string safe=message.Replace(connection.Password,"[password]").Replace("\r"," ").Replace("\n"," ");
                if(safe.Length>4000) safe=safe.Substring(0,4000)+" [truncated]";
                string path=Path.Combine(Path.GetDirectoryName(receipt.Build.File),"GeoHopper-output.log");
                File.AppendAllText(path,DateTime.UtcNow.ToString("o",CultureInfo.InvariantCulture)+" | "+receipt.SolveId+" | "+safe+Environment.NewLine);
            }
            catch(IOException) { }
            catch(UnauthorizedAccessException) { }
        }
        /// <summary>Opens once per calculation, or reuses a verified project across point/plate/anchor and phase queries.</summary>
        private static async Task<int> AcquireOutput(HttpClient input,ConnectionData connection,CalculationReceipt receipt,string phase,Action<string> report)
        {
            OutputSession session;
            if(OutputSessions.TryGetValue(connection.Port,out session))
            {
                if(session.Receipt.Build.ConnectionFingerprint!=connection.Fingerprint)
                    throw new InvalidOperationException("Output session belongs to different connection settings. Restore the previous connection and close its managed session before changing credentials.");
                if(session.Receipt.SolveId!=receipt.SolveId)
                    await ReleaseOutput(connection,report).ConfigureAwait(false);
                else
                {
                    using(var output=OutputHttp(connection,session.Port))
                    {
                        OutputIdentity identity;
                        try { identity=await OutputProject(output,connection.Password).ConfigureAwait(false); }
                        catch(HttpRequestException ex) { if(!ConnectionRefused(ex)) throw; identity=null; }
                        if(identity!=null)
                        {
                            CheckOutputIdentity(session,identity);
                            OutputLog(receipt,connection,"reuse port="+session.Port);
                            return session.Port;
                        }
                    }
                    OutputSession removed; OutputSessions.TryRemove(connection.Port,out removed);
                    OutputLog(receipt,connection,"previous Output project is closed; reopening");
                }
            }
            report("Opening calculated phase in PLAXIS Output...");
            Dictionary<string,object> feedback=await Command(input,connection.Password,"view "+phase).ConfigureAwait(false);
            string diagnostic=new JavaScriptSerializer().Serialize(feedback).Replace(connection.Password,"[password]");
            if(diagnostic.Length>4000) diagnostic=diagnostic.Substring(0,4000)+" [truncated]";
            OutputLog(receipt,connection,"view response: "+diagnostic);
            double number;
            try { number=NumericResult(feedback); }
            catch(Exception ex) { throw new InvalidOperationException("PLAXIS view returned an invalid Output server port: "+ex.Message+" Response: "+diagnostic); }
            if(number<1 || number>65535 || number!=Math.Truncate(number) || number==connection.Port)
                throw new InvalidOperationException("PLAXIS view returned an invalid Output server port. Response: "+diagnostic);
            session=new OutputSession(receipt,(int)number);
            OutputSessions[connection.Port]=session;
            // Wait only for this returned endpoint. Never repeat view on a startup timeout.
            using(var output=OutputHttp(connection,session.Port))
            {
                for(int attempt=0;attempt<6;attempt++)
                {
                    OutputIdentity identity=null;
                    try { identity=await OutputProject(output,connection.Password).ConfigureAwait(false); }
                    catch(HttpRequestException ex) { if(!ConnectionRefused(ex)) throw; }
                    if(identity!=null)
                    {
                        CheckOutputIdentity(session,identity);
                        OutputLog(receipt,connection,"ready port="+session.Port+" file="+receipt.Build.File);
                        return session.Port;
                    }
                    if(attempt<5) await Task.Delay(200).ConfigureAwait(false);
                }
            }
            throw new InvalidOperationException("Output did not load the calculated project. Inspect Output before retrying; view was not repeated.");
        }
        /// <summary>Closes only the acquired project, verifies release before build/recalculation, and never terminates an Output process.</summary>
        private static async Task ReleaseOutput(ConnectionData connection,Action<string> report)
        {
            OutputSession session;
            if(!OutputSessions.TryGetValue(connection.Port,out session)) return;
            if(session.Receipt.Build.ConnectionFingerprint!=connection.Fingerprint)
                throw new InvalidOperationException("Managed Output uses different connection settings. Restore the previous settings before cleanup.");
            report("Releasing previous GeoHopper Output project...");
            try
            {
                using(var output=OutputHttp(connection,session.Port))
                {
                    OutputIdentity identity;
                    try { identity=await OutputProject(output,connection.Password).ConfigureAwait(false); }
                    catch(HttpRequestException ex) { if(!ConnectionRefused(ex)) throw; identity=null; }
                    if(identity!=null)
                    {
                        CheckOutputIdentity(session,identity);
                        OutputLog(session.Receipt,connection,"close project port="+session.Port);
                        // Native Server.close (/environment) closes the current project.
                        // The global close command terminates Output and is intentionally not used.
                        await PlaxisClient.PostAsync(output,"environment",PlaxisClient.Map("name","close","filename",""),connection.Password).ConfigureAwait(false);
                        OutputLog(session.Receipt,connection,"close acknowledged; verifying release port="+session.Port);
                        bool closed=false;
                        for(int attempt=0;attempt<6;attempt++)
                        {
                            try { identity=await OutputProject(output,connection.Password).ConfigureAwait(false); }
                            catch(HttpRequestException ex) { if(!ConnectionRefused(ex)) throw; identity=null; }
                            if(identity==null) { closed=true; break; }
                            string difference=OutputIdentityDifference(session,identity);
                            if(difference.Length>0)
                            {
                                // An acknowledged close may reveal another already open project.
                                // Release our ownership without closing or reading that project.
                                OutputLog(session.Receipt,connection,"after acknowledged close, active project changed ("+difference+"); leaving it untouched");
                                closed=true;
                                break;
                            }
                            if(attempt<5) await Task.Delay(200).ConfigureAwait(false);
                        }
                        if(!closed) throw new InvalidOperationException("Output project did not close. Build/calculation was not started; close Output manually and retry.");
                    }
                }
                OutputSession removed; OutputSessions.TryRemove(connection.Port,out removed);
                OutputLog(session.Receipt,connection,"released");
            }
            catch(Exception ex)
            {
                OutputLog(session.Receipt,connection,"cleanup failed: "+ex.Message);
                throw;
            }
        }
    }
}
