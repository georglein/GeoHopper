# Validation scope

## HSsmall property compatibility (0.14.0.2)

PLAXIS rejected the legacy UseDefault switch in the native joint test. Remove that
switch while retaining every explicit physical parameter, and use current native
property casing. The protocol double now rejects UseDefault. Full build: 489
assertions passed, 25 embedded icons verified. Native material acceptance and
read-back remain pending; synthetic tests do not validate vendor material semantics.

## Native model-type hotfix (0.14.0.1)

The maintainer reported PLAXIS rejecting Axisymmetric and requiring axisymmetry.
The adapter now translates the display label; the encrypted build double rejects
invalid native model-type labels. The full build passed 489 assertions and checked
25 embedded icons. Native transfer must be retried; HSsmall field acceptance is
still pending. The first sandboxed run could not complete its loopback protocol
test; the full run with loopback access passed.

## Virtual laboratory WP1 (0.14.0.0)

The WP1 full build passed **489 automated assertions** and verified 25 embedded icons.
Adds headless validation for the HSsmall parameter domain, radians/SI, material/model
identity, axisymmetric radii/margin and unsupported analysis/quantity rejection.
Encrypted build tests check native ModelType, every exposed HSsmall numeric value,
explicit advanced settings, one material assignment and no accidental analysis commands.
HSsmall rejection must stop before polygon creation. Existing suites remain regressions
for Plane strain, MC/elastic materials, analysis, results and Output ownership.
Native HSsmall property acceptance is not proven by protocol doubles; the maintainer
must verify the transferred values using docs/VIRTUAL-LAB-WP1-TEST.md.


Previous baseline: **0.13.1.2**, 24 embedded component icons. The last full build
passed **455 assertions** (2026-11-02). Subsequent version sections are historical records: their
counts and pending statuses apply at the time, unless superseded below.

The current full build passed 489 automated assertions covering geometry/material validation,
analysis phases, encrypted Input/Output protocol handling, sampled results and numerical
metrics. Icon dimensions and embedded resource presence are also checked during build.

Tests run production C# against isolated local protocol doubles, using the encryption
module from the installed PLAXIS Python distribution as an independent codec oracle.
They do not run the PLAXIS FE engine or validate a physical engineering design.

Live development checks have exercised geometry/material transfer, contact/load creation,
meshing and phase calculation in PLAXIS 2D 2025.1. Production C# Output metadata and
sampled displacement reads have also been checked against a solved development model.
The maintainer subsequently reported the excavation/results demo working after 0.8.0.1
and the Automatic chain working. Detailed numerical comparisons and long-run resource
acceptance are not documented as complete.

No private GH/PLAXIS files or numeric results from the development demo are distributed.
Users must independently check their model assumptions, units, contact sides, phase
activation, convergence and mesh/domain sensitivity. Other software versions remain
unverified until tested explicitly.

## Excavation WP1 (0.5.0.0)

The full build passed 177 assertions, including 27 new plate core/transfer checks.
Coverage includes invalid stiffness/materials, duplicate and overlapping plates, contour
bounds, full activation snapshots, material deduplication, staged GUID replacement,
failure propagation and model fingerprint invalidation. All 17 icons are embedded.
The plate line preview, existing GH document port migration, native plate material
property acceptance and actual PLAXIS meshing remain pending interactive acceptance.
See docs/WP1-PLATES-TEST.md. No live server was modified during this implementation.

## Excavation WP2 (0.6.0.0)

The build passed 210 assertions, including 33 new excavation checks. Tests cover
plate/soil contact geometry, matching opposite faces, excavation activation, stale plate
references, initial-state eligibility, K0 command generation, plate-line refinement, and
failure propagation. All 18 component icons are embedded.

These are core and encrypted protocol-double checks. Native positive/negative side mapping,
mesh behavior, K0 property acceptance and physical excavation convergence remain pending
joint live acceptance in docs/WP2-EXCAVATION-TEST.md. No live PLAXIS model was modified.

## Excavation WP3 (0.7.0.0)

The full build passed 248 assertions, including 38 new anchor core/transfer checks.
All 20 component icons are embedded. Existing component GUIDs remain unchanged.
Coverage includes per-anchor stiffness and spacing, material deduplication, endpoint
attachment validation, activation snapshots, staged object resolution, explicit disabling
of prestress adjustment, removal in later phases, and native-command failure propagation.

Native command names and properties were checked against the installed PLAXIS command
reference. Automated tests use protocol doubles; they do not confirm native property
acceptance, element connectivity or physical convergence. Joint WP2 and WP3 calculation
acceptance remains pending. See docs/WP3-STRUTS-TEST.md. No live model was modified.

## Anchor staged-property hotfix (0.7.0.1)

The full build passed 250 assertions. The protocol double now rejects the invalid
setproperties anchor setter and requires a property-level set with phase and value.
Two additional checks cover phase/anchor failure diagnostics and refusal to calculate
a partial build. The setter follows the installed native Python staged-property API.
The isolated native probe could not establish a new server session; native acceptance
of this hotfix remains pending in the user's running PLAXIS instance.

## Anchor cut-element correction (0.7.0.2)

The maintainer's native diagnostics confirmed GH_Anchor_Strut1 is a SourceFeature,
without AdjustPrestress. Native apply NodeToNodeAnchors "setproperties"
"AdjustPrestress" GH_Phase_Initial False returned GH_Anchor_Strut1_1: OK.
This supersedes the unverified property-level setter introduced in 0.7.0.1.

The full build passed 252 assertions. The fixture rejects direct prestress writes on SourceFeatures and models values on
separate generated anchor elements. Checks cover all elements in all six test phases,
one apply per phase, no apply for anchor-free models, and error propagation.
The complete Grasshopper build and calculation remain pending joint acceptance.

## Excavation WP4 (0.8.0.0)

WP3 was confirmed working by the maintainer after 0.7.0.2. WP4 adds 37 assertions:
18 structural core/preview checks and 19 encrypted Input/Output transfer checks.
The full build passes 289 assertions and embeds 23 component icons.
Coverage includes active IDs and phases, independent Output GUIDs, two cut parts,
duplicate nodal rows, signed forces, modern anchor N, strict m/N units, mismatched
arrays, missing values, coordinate mismatch, project switches and stale solve receipts.
Preview tests cover scale zero, displacement-only exaggeration and coincident nodes.

Reference verification used the installed PLAXIS 2D 2025.1 manual sections 9.4.5/9.4.9,
the installed Python wrapper list protocol and official 2024.1 compatibility notes.
No live PLAXIS model was modified. Output source names, list/array envelopes, native
force/displacement values and GH preview remain pending joint acceptance using
[WP4-STRUCTURAL-RESULTS-TEST.md](../docs/WP4-STRUCTURAL-RESULTS-TEST.md).

## Structural list-handle compatibility (0.8.0.1)

The maintainer reached GH_Plate_LeftWall_1 / X successfully, but the direct-JSON decoder
rejected the getresults object envelope. The installed scripting wrapper supports
listable result objects through count/sublist. Seven new transfer assertions cover
plate and anchor list handles, JSON scalar items, failed/truncated/oversized lists and
late nonnumeric values. Native end-to-end acceptance of this compatibility fix is pending.

## Maintainer demo feedback

After installing 0.8.0.1, the maintainer reported the demo working in Grasshopper.
This records an initial live workflow check, not a completed quantitative comparison
of every structural result or an independent engineering validation.

## Build save modes (0.9.0.0)

The suite covers unique filenames, custom names and optional extensions, fixed targets
with or without an existing file, rejection of invalid modes/names before HTTP, no
pre-build save, and final-save failure without a completed path. Analysis checks cover
fixed-path calculation and rejection of an earlier receipt after rebuilding to that same path.
The protocol double confirms command sequences, not native filesystem overwrite semantics.
Native replacement, Calculate/result continuity and saved-GH port migration remain pending.
See docs/SAVE-MODES-TEST.md for the interactive acceptance sequence.

## Optimization WP1: automatic Build (0.10.0.0)

Adds 22 deterministic trigger-policy assertions with a simulated monotonic clock.
Coverage includes manual edges, automatic entry, slider debounce, unchanged snapshots,
latest-input replacement during busy builds, mode changes, invalidation and failure pause.
The full protocol suite remains in place; all 23 existing icons are retained.
These tests do not exercise the live GH scheduler, saved-document migration or PLAXIS UI.
See docs/WP1-AUTOMATIC-BUILD-TEST.md for required interactive acceptance. Calculate and
result readers remain manual; this is not an Octopus-compatible evaluation handshake yet.

## Optimization WP2: automatic analysis and results (0.11.0.0)

Adds 19 reservation/recovery assertions, including concurrent contenders and deferred
production Build/Calculate/point/structural entry points without HTTP. Four encrypted
workflow assertions exercise automatic build/solve and point/plate/anchor results.
Existing failure, stale-receipt and protocol regressions remain in the full suite.
WP1 was accepted by the maintainer: slider changes during a run are applied afterwards,
and switching back to Manual works. WP2 live scheduling and native acceptance are pending.
No automated test executes the PLAXIS FE engine or the live GH scheduler.
See docs/WP2-AUTOMATIC-ANALYSIS-TEST.md for gravity-wall and excavation checks.

## Synchronous Automatic (0.12.0.0)

Replaces 22 obsolete debounce assertions with 15 immediate-trigger and three synchronous
completion/context/exception checks; removes two obsolete deferred-timer checks. The suite
now contains 351 assertions. The encrypted analysis, point and structural workflow probes
use the same SynchronousEvaluation bridge as production components. Port exclusion and
connection-wide failure-pause checks remain. No test runs the native FE engine or Octopus.
Native UI responsiveness, variant/objective association and Octopus failed-objective behavior
remain pending; see docs/SYNCHRONOUS-AUTOMATIC-TEST.md.

## Point loads and schematic previews (0.13.0.0)

Adds point-load host validation (including concave region membership), shared load-ID
uniqueness, signed force commands, zero moment, activation and fingerprint assertions.
The encrypted analysis fixture covers mixed point/line loads, fresh staged handles,
load installation/removal and native pointload failure before meshing. Pure glyph tests
check resultant direction, arrow-tip location, zero-force omission and magnitude-independent
length. These tests do not render Rhino or execute native PLAXIS geometry/FE calculations.
The new icon is exported at 24/48/96 pixels and embedded in the compiled plugin.
Native and viewport acceptance: docs/POINT-LOAD-PREVIEW-TEST.md (pending).

## Shared Output lifecycle (0.13.1.0)

OutputSessionProbe and test_output_sessions.py drive the real adapters through encrypted
Input and Output doubles. Scenarios cover repeated point/plate/anchor reads, eager Calculate
opening followed by readers of a different phase, delayed readiness, same-path replacement,
recalculation, manual project closure, externally switched files/GUIDs, failed close, and
an invalid view port with the returned value retained in diagnostics. Tests count view and
close calls, enforce cleanup before Input replacement/solve, and require new Output queries
after replacement. Fixture state changes occur before HTTP replies to avoid test races.

These tests do not execute native PLAXIS, verify actual memory/GDI release, or inspect a
live Rhino viewport. Native acceptance remains pending in docs/OUTPUT-SESSION-TEST.md.


## Native idle Output response regression (0.13.1.1)

A read-only probe against the installed native Output server confirmed HTTP 404 with
reason `No active project` on `/namedobjects` after closure. The lifecycle fixture now
returns that response for closed projects, covering replacement, recalculation and
manual closure. Additional cases reject an unrelated identity-lookup 404, a close-command
404 (even with the same reason), and authentication failure during close verification.
The synchronous evaluation bridge is unchanged. Full native optimization and resource
behavior still require the joint Grasshopper test; mocks cannot establish those results.


Output lifecycle 0.13.1.2: A different active identity after an acknowledged close
releases the old session without closing the newly exposed project. Identity changes
before closing or reading still fail. Regression tests cover file, title and GUID
changes after close, next-variant results and exactly one close. The native log showed
a successful close followed by changed identity; whether an older project became active
is inferred, not directly observed. Confirm with a short native optimization run.
