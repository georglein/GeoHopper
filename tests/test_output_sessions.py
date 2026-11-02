"""Exercise shared Output ownership, cleanup and variant freshness without running PLAXIS."""
import json
import tempfile
import threading
import uuid
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer
import encryption
import test_analysis as fixture

INFO, SOURCE, PART = [str(uuid.uuid4()) for _ in range(3)]
events = []


class Input(fixture.Handler):
    """Record project transitions and emulate externally changed Output state."""
    def do_POST(self):
        if self.path == "/test-control":
            raw = json.loads(self.rfile.read(int(self.headers["Content-Length"])))
            req = json.loads(encryption.decrypt(raw["RequestData"], raw["Code"], fixture.PASSWORD))
            scenario = req["action"]["scenario"]
            if scenario == "manual-close": fixture.state["closed"] = True
            elif scenario == "foreign": fixture.state["output_file"] += ".foreign"
            elif scenario == "identity": fixture.state["output_info"] = str(uuid.uuid4())
            else: fixture.state[scenario] = True
            Output.reply(self, req, {})
            return
        super().do_POST()

    def observe_command(self, command):
        """Apply simulated view state before returning HTTP, avoiding a fixture race."""
        if command.startswith("view "):
            events.append("view")
            fixture.state["closed"] = False
            fixture.state["output_file"] = fixture.state["file"]
            fixture.state["output_info"] = INFO
            fixture.state["output_title"] = "GeoHopper:AnalysisDemo"
        if command.startswith("calculate "): events.append("calculate")

    def observe_environment(self):
        """Record Input replacement before returning its acknowledgement."""
        events.append("new")


class Output(BaseHTTPRequestHandler):
    """Expose a loaded project and deterministic point/plate/anchor result namespaces."""
    def log_message(self, *_):
        """Never log credentials or traffic."""
        pass

    def reply(self, req, response):
        """Send an authenticated native envelope."""
        response["ReplyCode"] = req["ReplyCode"]
        data, iv = encryption.encrypt(json.dumps(response), fixture.PASSWORD)
        body = json.dumps({"Response": data, "Code": iv}).encode()
        self.send_response(200)
        self.send_header("Content-Type", "application/json")
        self.send_header("Content-Length", str(len(body)))
        self.end_headers()
        self.wfile.write(body)

    def do_POST(self):
        """Track open views, delayed readiness, project close and exact values from each view."""
        raw = json.loads(self.rfile.read(int(self.headers["Content-Length"])))
        req = json.loads(encryption.decrypt(raw["RequestData"], raw["Code"], fixture.PASSWORD))
        action, state = req["action"], fixture.state
        info = state.get("output_info", INFO)
        # Reproduce the native idle-server response after project close, and distinguish
        # unrelated endpoint/authentication failures from that specific state.
        failure = None
        if self.path == "/namedobjects" and state.get("closed"):
            failure = (404, "No active project")
        if self.path == "/namedobjects" and state.get("identity-404"):
            failure = (404, "Not Found")
        if self.path == "/environment" and state.get("close-404"):
            failure = (404, "No active project")
        if self.path == "/namedobjects" and state.get("closed") and state.get("verify-401"):
            failure = (401, "Unauthorized")
        if failure:
            self.send_response(*failure)
            self.send_header("Content-Length", "0")
            self.end_headers()
            return
        if self.path == "/environment":
            assert action == {"name": "close", "filename": ""}, action
            events.append("close")
            if not state.get("close-failure"): state["closed"] = True
            if any(state.get("reveal-" + field) for field in ("file", "guid", "title")):
                state["closed"] = False
                events.append("revealed")
                if state.get("reveal-file"): state["output_file"] += ".other"
                if state.get("reveal-guid"): state["output_info"] = str(uuid.uuid4())
                if state.get("reveal-title"): state["output_title"] = "Other project"
            response = {}
        elif self.path == "/namedobjects":
            name = action["namedobjects"][0]
            available = not state.get("closed", False)
            if name == "GeneralInfo" and state.get("ready_delay", 0):
                state["ready_delay"] -= 1
                available = False
            if name.startswith("GH_Plate_") or name.startswith("GH_Anchor_"):
                state["source_name"] = name
            guid = info if name == "GeneralInfo" else SOURCE if name.startswith(("GH_Plate_", "GH_Anchor_")) else str(uuid.uuid5(uuid.NAMESPACE_DNS, name))
            state.setdefault("output_names", {})[guid] = name
            response = {"namedobjects": {name: {"success": available, "returnedobject": {"guid": guid, "type": name}}}}
        elif self.path == "/propertyvalues":
            q = action["propertyvalues"]
            owner, prop = q["owner"], q["propertyname"]
            values = {"Filename": state.get("output_file", state["file"]), "Title": state.get("output_title", "GeoHopper:AnalysisDemo"),
                      "UnitLength": "m", "UnitForce": "N", "Name": state.get("output_names", {}).get(owner, state.get("source_name", "") + "_1")}
            response = {"queries": {owner: {"properties": {prop: {"value": values[prop]}}}}}
        elif self.path == "/list":
            q = action["listqueries"][0]
            value = 1 if q["method"] == "count" else [{"guid": PART, "type": "Plate"}]
            response = {"listqueries": [{"success": True, "methodname": q["method"], "outputdata": value}]}
        elif self.path == "/commands":
            command, = action["commands"]
            parts = command.split()
            assert not state.get("closed"), command
            assert parts[0] in ("getsingleresult", "getresults"), command
            # A different view produces a different result, exposing stale reuse after replacement.
            version = max(1, events.count("view"))
            if parts[0] == "getsingleresult":
                value = -.001 * version
                events.append("point:" + str(version))
            else:
                field = parts[3].split(".")[-1]
                anchor = state.get("source_name", "").startswith("GH_Anchor_")
                value = {"X": [-1, 1] if anchor else [-1, -1], "Y": [-.5, -.5] if anchor else [-4, 0],
                         "Ux": [.001 * version] * 2, "Uy": [-.002] * 2,
                         "N": [100 * version] * 2, "Nx2D": [100] * 2, "Q2D": [20] * 2, "M2D": [30] * 2}[field]
                events.append(("anchor:" if anchor else "plate:") + str(version))
            response = {"commands": [{"feedback": {"success": True, "returnedobjects": [{"type": "JSON", "json": value}]}}]}
        else: raise AssertionError(self.path)
        self.reply(req, response)


if __name__ == "__main__":
    input_server = ThreadingHTTPServer(("127.0.0.1", 0), Input)
    output_server = ThreadingHTTPServer(("127.0.0.1", 0), Output)
    for server in (input_server, output_server):
        threading.Thread(target=server.serve_forever, daemon=True).start()
    check = fixture.check
    try:
        with tempfile.TemporaryDirectory(prefix="GeoHopper-output-") as folder:
            for scenario in ("repeat", "eager", "delayed", "reveal-file", "reveal-guid", "reveal-title", "rebuild", "recalculate", "manual-close", "foreign", "identity", "close-failure", "identity-404", "close-404", "verify-401"):
                events.clear()
                result = fixture.run(input_server.server_port, folder, mode="sessions-" + scenario,
                                     output_port=output_server.server_port, ready_delay=2 if scenario == "delayed" else 0)
                check(scenario + " reads point plate and anchor from one session", result["Success"])
                if scenario in ("foreign", "identity", "close-failure", "identity-404", "close-404", "verify-401"):
                    check(scenario + " stops before replacing Input", not result["SecondSuccess"] and events.count("new") == 1)
                    check(scenario + " creates no additional Output", events.count("view") == 1)
                    check(scenario + " refuses unsafe or failed cleanup", events.count("close") == (1 if scenario in ("close-failure", "verify-401") else 0))
                else:
                    check(scenario + " completes subsequent reads", result["SecondSuccess"])
                    expected = 2 if scenario in ("rebuild", "recalculate", "manual-close", "reveal-file", "reveal-guid", "reveal-title") else 1
                    check(scenario + " avoids redundant view calls", events.count("view") == expected)
                    if scenario in ("rebuild", "recalculate") or scenario.startswith("reveal-"):
                        check(scenario + " closes old project exactly once", events.count("close") == 1)
                        close = events.index("close")
                        check(scenario + " closes before next view", close < len(events) - 1 - events[::-1].index("view"))
                        if scenario == "rebuild" or scenario.startswith("reveal-"): check("Cleanup precedes new Input project", close < len(events) - 1 - events[::-1].index("new"))
                        else: check("Cleanup precedes recalculation", events[close + 1] == "calculate")
                        check(scenario + " queries new variant namespace", "point:2" in events and "plate:2" in events and "anchor:2" in events)
            events.clear()
            result = fixture.run(input_server.server_port, folder, mode="sessions-repeat", output_port=output_server.server_port, bad_port=-1)
            check("Invalid view response includes returned value", not result["Success"] and '"json":-1' in result["Error"])
            check("Invalid view does not trigger repeated opening", events.count("view") == 1)
    finally:
        for server in (input_server, output_server):
            server.shutdown()
            server.server_close()
