# Optimization WP2: automatic calculation and results

> Historical test guide for the version stated below. Its asynchronous Automatic,
> debounce and queued-input expectations are obsolete from 0.12.0.0 onward.
> For 0.13.1.2 use [SYNCHRONOUS-AUTOMATIC-TEST.md](SYNCHRONOUS-AUTOMATIC-TEST.md)
> together with [OUTPUT-SESSION-TEST.md](OUTPUT-SESSION-TEST.md).

Version 0.11.0.0. No new components; 23 existing icons remain unchanged.
Use the existing dedicated gravity-wall project. Keep private examples outside Git.

1. Open Rhino/GH and start the PLAXIS Input server. Check the existing marker and connection.
2. Calculate, Read Results, Plate Results and Anchor Results now have Mode after their
   existing inputs. If missing in a saved component, insert a fresh instance and reconnect.
3. Use a shared Value List: Manual = "Manual", Automatic = "Automatic". Start with Manual.
   Confirm the existing Build -> Calculate -> Read buttons still work individually.
4. Set Build to Replace file with a dedicated demo filename. Connect the same mode list
   to Build, Calculate and Read Results. Keep Built model -> Calculate and Calculated model
   -> Read Results wired normally. Set Open Output as desired before starting the test.
5. Select Automatic. Expect one Build, then Calculate, then Read. Inspect Success, Info,
   Error and the displacement/rotation panels. No buttons are needed.
6. Change a valid wall-width slider. Check the final PLAXIS geometry and updated outputs.
   Compare with the identical definition evaluated manually. Preserve relative interior
   measurement positions as the wall changes shape.
7. Recompute unchanged GH inputs: no new job. Change only point position or requested phase:
   only the reader should run. Do not connect the optimizer yet.
8. Change geometry during a calculation/read. The active native job may finish; a new Build
   must wait for its port reservation. Only current successful receipts may publish results.
   Intermediate slider variants can be skipped: this is latest-input interactive behavior.
9. On the excavation demo, connect Plate Results and Anchor Results to the calculated model.
   Set both to Automatic, request valid active structures/phases and compare with PLAXIS
   Output. Readers must serialize, including when different phases are requested.
10. With no active calculation, stop the Input server and request a new valid model. Expect
    failure and a connection-wide automatic pause, not repeated HTTP jobs. Restart the server,
    inspect the project, then switch the shared mode list Manual -> Automatic to resume.
11. Switch to Manual. Input changes must no longer trigger jobs. Already running native work
    is not cancelled. Save/reopen the GH definition to check port and mode persistence.

A failed/invalid model must not produce numerical placeholders or reuse old results.
This test validates GH scheduling and native behavior, beyond the headless protocol tests.
Record any exact Error panel text and the stage at which it occurred.
