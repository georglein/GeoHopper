# Excavation demo work packages

## WP1 HSsmall property hotfix (0.14.0.2)

Checkpoint: 7d15841. Remove the native-rejected legacy UseDefault switch; retain
explicit material values and align property casing with the current vendor reference.
Full build passed 489 assertions and verified 25 icons. Installed through publish.ps1
with Rhino closed; previous deployment: artifacts/backups/20261128-103956-782.
Native material transfer and value inspection remain pending in the joint GH test.

## WP1 native model-type hotfix (0.14.0.1)

Checkpoint: 35a25bd. Translate Axisymmetric to native axisymmetry without changing
Grasshopper ports or labels. Full build: 489 assertions passed, 25 icons verified.
Published via publish.ps1 with Rhino closed. Previous binary backup:
artifacts/backups/20261127-201447-936. Native GH/PLAXIS retest remains pending;
HSsmall and axisymmetric models remain geometry/material-only.

## Virtual laboratory WP1 (0.14.0.0)

Checkpoint: 5e7d4d2. Branch: codex/virtual-lab-wp1.
Implements HSsmall material transfer and appended Model type selection, with 25 icons.
The full build passed 489 automated assertions; no native user model was changed.
Published 0.14.0.0 to dist through publish.ps1 with Rhino closed. Previous deployment
backup: artifacts/backups/20261127-171738-699. Native joint acceptance remains pending.
Axisymmetric and HSsmall remain geometry/material-only; ordinary plane-strain workflows
retain their defaults. New model/material inputs participate in change detection.
Native acceptance is pending: follow VIRTUAL-LAB-WP1-TEST.md. No reference curves or
optimization results have been produced. WP2 adds general boundaries/displacements and
confinement, WP3 adds history results, WP4 adds GH sensitivity/inverse identification.


## Previous baseline (0.13.1.2)

24 components; latest full build passed 455 automated assertions. The excavation demo
was reported working after 0.8.0.1; Manual/Automatic chaining was exercised jointly.
Point loads/previews and shared Output lifecycle are implemented. Groundwater and SSR
are not implemented. Engineering validation and sustained native resource checks remain
separate from workflow confirmation.

The entries below are **historical records at each version**. Their test counts, pending
checks, branches and installation paths are not the current release instructions.
Use [README](../README.md), [component catalogue](COMPONENTS.md) and
[validation scope](../tests/VALIDATION.md) for current behavior and test status.
The 0.10/0.11 debounce/background Automatic design was replaced in 0.12.

The goal is a dry excavation with two plate walls, one horizontal strut, staged removal
of soil, and structural results returned to Grasshopper. Components remain generic.
The demo is built interactively with the maintainer; no GH/PLAXIS examples are published.

## WP1 - Walls and structural elements

Baseline checkpoint: 41c1348. Branch: codex/wp1-plates. Candidate: 0.5.0.0.
Implementation: Plate Material, Plate, optional Model.Plates and Phase.Active plates,
plate creation/material assignment/staged activation, line preview and embedded icons.
Automated validation: build.ps1 passed all 177 assertions and verified 17 icons.
See tests/VALIDATION.md and artifacts/staging logs.
Local installation: 0.5.0.0 published to dist with Rhino closed; prior binaries backed up
under artifacts/backups/20261022-135356-052. No GitHub push or merge performed.
Live acceptance: maintainer reported that WP1 worked successfully. See WP1-PLATES-TEST.md.

## WP2 - Contacts and excavation

Baseline checkpoint: b0d167a. Branch: codex/wp2-excavation. Candidate: 0.6.0.0.
Implemented: Plate Interface, host-aware activation validation, matching opposite faces,
plate-line mesh refinement, and restricted automatic dry K0 initialization.
Build: passed all 210 automated assertions; 18 icons embedded.
Local installation: 0.6.0.0 installed with Rhino closed. Previous binaries backed up
under artifacts/backups/20261026-230542-134.
Live acceptance: pending.
Follow WP2-EXCAVATION-TEST.md. Do not claim native convergence from protocol tests.
No GitHub push or merge is part of this work package.

## WP3 - Strut and deeper excavation

Baseline checkpoint: 2fea739. Branch: codex/wp3-struts. Candidate: 0.7.0.0.
Implemented: Anchor Material, Node-to-Node Anchor, optional plate attachments,
Model.Anchors and Phase.Active anchors, native transfer/activation and matching icons.
Build: passed all 248 automated assertions; 20 component icons embedded.
Local installation: 0.7.0.0 installed with Rhino closed. Previous binaries backed up
under artifacts/backups/20261027-082529-863. Joint live acceptance: confirmed after 0.7.0.2.
The maintainer subsequently confirmed the strut workflow succeeds after the anchor correction.
Follow WP3-STRUTS-TEST.md. No merge to main or GitHub push is part of this package.

## WP4 - Structural results

Checkpoint: f2a0e8a. Branch: codex/wp4-structural-results. Candidate: 0.8.0.0.
WP3 was confirmed working by the maintainer after the 0.7.0.2 correction.
Implemented Plate Results, Anchor Results and Plate Deformation Preview, with matching
icons, English documentation and regression tests. Build: 289 assertions passed;
23 embedded icons verified. Installed 0.8.0.0 with Rhino closed. Prior binaries backed up
under artifacts/backups/20261028-085141-598.
Joint native acceptance: pending. Follow WP4-STRUCTURAL-RESULTS-TEST.md.
No merge or GitHub push is included.

## Resuming after interruption

Inspect Git status, this file and the latest commit before editing. Existing functionality
must remain compatible. Preserve English documentation and SI units. Private test models
stay outside the repository. Never publish binaries while Rhino runs. Commit each coherent
implementation state and record pending native acceptance rather than claiming it passed.

## WP3 hotfix - staged anchor property (0.7.0.1)

Checkpoint: 9abdb31. Replaced the rejected AdjustPrestress setproperties call with
set GH_Anchor_<ID>.AdjustPrestress <phase> False. Progress diagnostics identify the
anchor and phase before the command. Full build: 250 assertions passed.
Published with Rhino closed; prior release backup: artifacts/backups/20261027-234527-810.
Joint native retest remains pending; keep the GH definition unchanged and rebuild.

## WP3 correction - generated anchor elements (0.7.0.2)

Checkpoint: 19b6eed. Native maintainer diagnostics showed the previous setter targeted
a SourceFeature rather than an anchor cut element. Use the confirmed apply command on
NodeToNodeAnchors once per phase; retain per-source activation. The earlier 0.7.0.1 fix
was insufficient. The replacement command passed the maintainer's native Initial-phase
test; the full GH build/solve remains pending. Build passed all 252 assertions.
Installed 0.7.0.2 with Rhino closed. Previous release backup:
artifacts/backups/20261028-082341-447. No GitHub push.

## WP4 result-list compatibility (0.8.0.1)

Checkpoint: 9cf25b1. Native testing confirmed source/part resolution reaches
GH_Plate_LeftWall_1; the first X array failed the JSON-only decoder. Added the native
listable result path with bounded slicing and seven regression assertions.
Build: all 296 assertions passed. Installed 0.8.0.1 with Rhino closed.
Previous release backup: artifacts/backups/20261028-221814-602.
Native read acceptance remains pending.

## Demo acceptance and source publication

The maintainer reported the 0.8.0.1 demo workflow working in the joint Grasshopper test.
Detailed numerical comparisons and engineering validation are not documented as complete.
The maintainer authorized publishing plugin source, icons, tests and documentation to
GitHub. Private GH/Rhino/PLAXIS models remain excluded; example folders are placeholders.

## Build save modes (0.9.0.0)

Checkpoint: 45fa60f. Branch: codex/build-save-modes.
Build Model appends Save mode and Base filename. New file generates a unique UTC/random
path; Replace file uses the selected fixed target. Neither creates pre-build model backups.
Existing GUIDs and port indexes remain unchanged; Backup file stays empty.
Regression coverage includes invalid filenames/modes, save failures, fixed-path calculation
and stale receipt rejection after a same-path rebuild. Native overwrite and saved-GH
migration acceptance remain pending; see docs/SAVE-MODES-TEST.md.
Build passed all 312 assertions and validated all 23 embedded icons. Installed 0.9.0.0
with Rhino closed. Previous plugin binaries: artifacts/backups/20261029-082456-629.
This deployment backup is separate from PLAXIS models. No GitHub push performed.

## Optimization WP1: automatic Build (0.10.0.0)

Checkpoint: f8f6ea0. Branch: codex/automatic-build-wp1.
No new components. Build Model appends Mode, default Manual, with Automatic debounce
of 500 ms. Latest-input scheduling is serial, drops obsolete waiting variants, and pauses
after a failed build. Manual retains its explicit rising-edge button behavior.
Callbacks are guarded against removal/locking; native in-flight commands are not cancelled.
Calculate and all result readers remain manual until WP2. Octopus synchronization is WP3.
Native acceptance is pending; use docs/WP1-AUTOMATIC-BUILD-TEST.md with the gravity-wall demo.
Build passed all 334 assertions and validated 23 embedded icons. Installed 0.10.0.0
with Rhino closed; previous plugin binaries: artifacts/backups/20261029-103129-352.
No GitHub push performed. Interactive acceptance remains pending.

## Optimization WP1 acceptance

The maintainer confirmed Automatic builds, latest slider changes after an active build,
and switching back to Manual. This confirms the jointly exercised WP1 behavior only.

## Optimization WP2: automatic calculation and result readers (0.11.0.0)

Checkpoint: beb0075. Branch: codex/automatic-analysis-wp2.
No new components. Mode is appended to Calculate, Read Results, Plate Results and Anchor
Results; default Manual. Shared ActionAutomation reuses debounce/lifecycle behavior and
PortJobs coordinates Build, Calculate and all Output readers atomically. Busy automatic
requests defer; actual failures pause the connection until explicit recovery. Calculate
identity now includes timeout and Open Output; stale successful snapshots are suppressed.
Native joint acceptance is pending; see docs/WP2-AUTOMATIC-ANALYSIS-TEST.md.
Build passed all 357 assertions and validated all 23 embedded icons. Installed 0.11.0.0
with Rhino closed. Previous plugin binaries: artifacts/backups/20261030-123455-968.
No GitHub push. Live GH/PLAXIS acceptance remains pending.

## Synchronous Automatic (0.12.0.0)

Checkpoint: 650e047. Branch: codex/synchronous-automatic.
Maintainer reported the WP2 chain working, then observed Octopus evaluating too quickly.
Read-only inspection of installed Octopus.gha (assembly version 1.0.0.0) found evaluator
calls to ComputeData followed by VolatileData/result extraction. GeoHopper's former delayed
background completion was incompatible with that evaluation boundary.
Automatic now returns its native work in the same GH evaluation; Manual is unchanged.
No third mode or new component. Native Octopus acceptance remains pending.
All 351 automated assertions passed; all 23 embedded icons were verified. Installed
0.12.0.0 with Rhino closed. Previous binaries: artifacts/backups/20261030-182127-200.
No GitHub push; native Octopus acceptance remains pending.

## Point loads and schematic previews (0.13.0.0)

One additive work package: Point Load, shared load assembly and phase activation,
region/plate host validation, and direct schematic arrows on Point Load and Line Load.
No optimizer scheduling or Output diagnostics changes are included. Source checkpoint:
1adc3ed. Native acceptance remains pending; follow POINT-LOAD-PREVIEW-TEST.md.

## Shared Output lifecycle (0.13.1.0)

Extends existing Build/Calculate/results adapters without new components or ports. Reuse
and verified project cleanup address repeated view calls during optimization. Checkpoint:
5a2599f. Automated protocol tests cover mixed readers, replacement, recalculation, manual
closure, readiness, invalid ports and foreign/failed cleanup. Native resource improvement
must be checked using OUTPUT-SESSION-TEST.md before accepting long unattended runs.
