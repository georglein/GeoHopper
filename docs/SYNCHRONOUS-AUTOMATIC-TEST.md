# Synchronous Automatic: native acceptance

Current target: 0.13.1.2. Synchronous Automatic was introduced in 0.12.0.0.
Same five action components, Mode inputs and wiring as before.
Automatic now blocks until its step finishes; Manual keeps the background button workflow.
No automatic debounce or latest-input queue remains. Rhino may not respond during a step.

1. Stop Octopus. Finish any active PLAXIS/Manual job before opening the updated demo.
2. Keep the existing dedicated project marker, connection and result points. Use Replace
   file with a dedicated test filename. Keep the two objective panels: absolute wall-head
   Ux and concrete quantity. Set Open Output false to defer opening until results are requested;
   Calculate and all readers share a verified Output session per calculation.
3. Confirm Manual Build -> Calculate -> Read works as before. Record parameter/target values.
4. Switch the connected Build, Calculate and readers together to Automatic. Do not click
   buttons. The GH evaluation should finish only after the complete chain. Compare its
   numerical values with the manual result for the identical model.
5. Change one valid geometry value and wait. Each change may block the UI immediately.
   For several edits use Manual, finish editing, then return to Automatic.
6. Start only a small Octopus test: two existing parameter sliders, two minimization
   objectives, one generation, Single Steps on and Rhino minimization off. Single Steps
   stops after a generation, not each variant. Octopus must not race through while PLAXIS
   is still processing the previous variant. Compare evaluation duration with manual runs.
7. Reinstate two recorded variants separately. Rebuild/recalculate and compare target values
   against their Octopus entries (account for display normalization). Inspect actual PLAXIS
   dimensions. This is the decisive parameter/result association check.
8. Recompute unchanged inputs: already current results may be reused without a new job.
   Switching modes explicitly can rearm evaluation. Plate/Anchor readers use the same path;
   compare these on the excavation demo if they are connected to an optimization.
9. Test failure behavior separately after stopping the search. With no active PLAXIS work,
   stop the server and request a changed model: expect error, no valid objectives and a
   connection-wide pause. Restore/inspect the server and rearm Manual -> Automatic.
   Whether Octopus aborts, rejects or continues after missing objectives must be checked;
   do not interpret missing/failed evaluations as valid Pareto candidates.

Do not rely on Rhino/Octopus Stop to interrupt a native request during a blocked UI step.
Existing HTTP timeouts apply. No PLAXIS project or GH demo is distributed with this guide.
