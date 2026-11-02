using System;
using System.Linq;
using System.Net.Http;
using System.Web.Script.Serialization;
using GeoHopper;

/// <summary>Drives production lifecycle methods against independent encrypted Input/Output fixtures.</summary>
internal static class OutputSessionProbe
{
    /// <summary>Changes fixture state only; this endpoint is never part of production code.</summary>
    private static void Control(ConnectionData connection,string scenario)
    {
        using(var http=new HttpClient(new HttpClientHandler { UseProxy=false }))
        {
            http.BaseAddress=new UriBuilder("http",connection.Host,connection.Port).Uri;
            SynchronousEvaluation.Run(()=>PlaxisClient.PostAsync(http,"test-control",PlaxisClient.Map("scenario",scenario),connection.Password));
        }
    }
    /// <summary>Reads point, plate and anchor results in the same calculation session.</summary>
    private static string ReadAll(CalculationReceipt receipt,ConnectionData connection)
    {
        var points=new[]{new ResultPointData("A","LeftSoil",new XY(-2,-1))};
        var point=SynchronousEvaluation.Run(()=>ModelBuilder.ReadResultsAsync(new ResultsRequest(receipt,"Deepen",points),connection,s=>{}));
        if(!point.Success) return point.Error;
        var plate=SynchronousEvaluation.Run(()=>ModelBuilder.ReadStructuralAsync(new StructuralRequest(receipt,"Deepen","Left",false),connection,s=>{}));
        if(!plate.Success) return plate.Error;
        var anchor=SynchronousEvaluation.Run(()=>ModelBuilder.ReadStructuralAsync(new StructuralRequest(receipt,"Deepen","Strut1",true),connection,s=>{}));
        return anchor.Success?"":anchor.Error;
    }
    /// <summary>Executes one isolated scenario with a fixed Replace-file path and reports both outcomes.</summary>
    internal static int Run(string[] args)
    {
        Console.InputEncoding=new System.Text.UTF8Encoding(false);
        var c=new ConnectionData("127.0.0.1",Int32.Parse(args[0]),Console.ReadLine());
        string scenario=args[2].Substring("sessions-".Length);
        var model=AnalysisProbe.StrutDemo();
        var build=SynchronousEvaluation.Run(()=>ModelBuilder.BuildAsync(model,c,args[1],s=>{},"Replace file"));
        string firstError=build.Error,secondError=""; bool second=true;
        if(build.Success)
        {
            var calc=SynchronousEvaluation.Run(()=>ModelBuilder.CalculateAsync(build.Receipt,c,1,scenario=="eager",s=>{}));
            firstError=calc.Success?ReadAll(calc.Receipt,c):calc.Error;
            if(firstError=="")
            {
                if(scenario=="rebuild" || scenario=="repeat" || scenario=="eager" || scenario=="delayed" || scenario=="manual-close" || scenario.StartsWith("reveal-"))
                {
                    if(scenario=="manual-close") Control(c,"manual-close");
                    if(scenario.StartsWith("reveal-")) Control(c,scenario);
                    secondError=ReadAll(calc.Receipt,c);
                    if(secondError=="" && (scenario=="rebuild" || scenario.StartsWith("reveal-")))
                    {
                        build=SynchronousEvaluation.Run(()=>ModelBuilder.BuildAsync(model,c,args[1],s=>{},"Replace file"));
                        secondError=build.Error;
                        if(build.Success)
                        {
                            calc=SynchronousEvaluation.Run(()=>ModelBuilder.CalculateAsync(build.Receipt,c,1,false,s=>{}));
                            secondError=calc.Success?ReadAll(calc.Receipt,c):calc.Error;
                        }
                    }
                }
                else if(scenario=="recalculate")
                {
                    calc=SynchronousEvaluation.Run(()=>ModelBuilder.CalculateAsync(build.Receipt,c,1,false,s=>{}));
                    secondError=calc.Success?ReadAll(calc.Receipt,c):calc.Error;
                }
                else
                {
                    Control(c,scenario);
                    var next=SynchronousEvaluation.Run(()=>ModelBuilder.BuildAsync(model,c,args[1],s=>{},"Replace file"));
                    secondError=next.Error;
                    if(next.Success) secondError="Unexpected successful build";
                }
                second=secondError=="";
            }
        }
        Console.WriteLine(new JavaScriptSerializer().Serialize(new{Success=firstError=="",Error=firstError,SecondSuccess=second,SecondError=secondError}));
        return 0;
    }
}
