# Build Model save modes: interactive acceptance

Current target: 0.13.1.2; save modes were introduced in 0.9.0.0.
Set Build Model to Manual for these button-driven checks. Use a dedicated demo and test output folder.
No native project was modified by the automated tests.

1. Start Rhino and open the existing GH demo. Start the PLAXIS Input server as usual.
   Check that Build Model has Save mode and Base filename after Build. If the saved
   component lacks these ports, insert a fresh Build Model and reconnect existing wires.
   Existing output indexes are unchanged; Backup file is deprecated and stays empty.
2. Keep Model and Connection connected. Set Folder to an absolute demo runs folder.
   Ensure the open PLAXIS Input project has Title `GeoHopper:<Model ID>` as before.
3. Connect a text Panel containing `New file` to Save mode. Connect a Panel containing
   `WallDemo` to Base filename. Press Build, wait for Success, and record Project file.
   Press Build again. Expect two distinct `WallDemo_<timestamp>_<suffix>.p2dx` paths.
   The timestamp uses UTC with milliseconds; the suffix contains eight hexadecimal characters.
   Neither run should create a new `_before` file. Existing old backups are not deleted.
4. Change Save mode to `Replace file`. Press Build: expect `WallDemo.p2dx`.
   Change a small geometry input and press Build again. Expect the same Project file,
   updated geometry in PLAXIS, and no extra timestamped run or automatic backup.
   Any existing file at this fixed path is the explicitly selected replacement target.
5. Run Calculate using the new Built model receipt. Verify results save to that same
   file and the existing result components still work. Each rebuild invalidates old receipts,
   even when its output path is unchanged.
6. Clear Base filename: the model ID becomes the base. Change the base to a new name:
   Replace file now creates/replaces that new target; the previous target stays untouched.
7. Save/reopen the GH definition and check both settings and existing wiring persist.
   Changing either setting must clear the previous build success until Build runs again.

A GH Value List can replace the mode Panel with two entries:

```text
New file = "New file"
Replace file = "Replace file"
```

Both modes rebuild from the GH definition; neither preserves unsaved manual Input edits.
A failed build can leave a partial model in Input. No automatic rollback is promised.
