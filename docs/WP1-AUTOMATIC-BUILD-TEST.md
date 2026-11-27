# Optimization WP1: automatic Build acceptance

> Historical test guide for the version stated below. Its asynchronous Automatic,
> debounce and queued-input expectations are obsolete from 0.12.0.0 onward.
> For 0.13.1.2 use [SYNCHRONOUS-AUTOMATIC-TEST.md](SYNCHRONOUS-AUTOMATIC-TEST.md)
> together with [OUTPUT-SESSION-TEST.md](OUTPUT-SESSION-TEST.md).

Use the existing gravity-wall GH demo with a dedicated marked PLAXIS Input project.
Version 0.10.0.0 adds no components and does not automate Calculate or result readers yet.

1. Start Rhino and the PLAXIS Input server. Open the demo and check Build Model has a
   Mode input after Base filename. If the saved component lacks it, insert a fresh Build
   Model and reconnect its wires. Existing port indexes and GUID are unchanged.
2. Connect a Value List to Mode:

   ```text
   Manual = "Manual"
   Automatic = "Automatic"
   ```

3. Select Manual. Change a wall slider: PLAXIS must remain unchanged. Press Build once:
   expect one successful transfer. This confirms the existing manual workflow.
4. Set Save mode to Replace file and choose a dedicated demo filename. Select Automatic:
   after 500 ms of stable valid inputs, the current model should build once without a button.
5. Change wall width, keeping adjoining soil geometry valid. Verify the updated dimensions
   in PLAXIS. Quickly move through several widths: the final stable setting must be built.
6. Recompute GH with unchanged inputs: no further build or save should occur. The Build
   button is ignored in Automatic. Watch the Automatic | Waiting/Building/Built status.
7. During a sufficiently long build, change width twice. The active build finishes, then
   only the latest valid model is built. Old results must not be presented for new inputs.
8. While a new change is waiting, select Manual: no queued automatic build should start.
   An already active native build is allowed to finish.
9. With PLAXIS idle, stop its server and change a valid input in Automatic. Expect an error
   and Automatic | Paused, not retries. Restart the server, inspect the dedicated project,
   then switch Manual -> Automatic to retry explicitly.
10. Run Calculate and Read manually on the latest successful build as before. Compare
    geometry and results with the same model built in Manual mode.
11. Save/reopen the GH definition and inspect ports and mode persistence. An enabled
    document saved in Automatic can build on reopening; use Manual when that is unwanted.

Native GH scheduling, saved-component migration and PLAXIS acceptance require this joint
test. Headless tests cover the trigger policy, not the Rhino UI or the FE engine.
Octopus must not be connected to this latest-input scheduler yet.
