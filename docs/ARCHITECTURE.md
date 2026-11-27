# Architecture

## Virtual laboratory foundation

MaterialData now carries MaterialKind (LinearElastic/MohrCoulomb/HSsmall). The legacy
constructor and commands remain compatible. Immutable HsSmallData owns the extra
stiffness/hardening controls. HSsmall is a normal continuum material for Region and
preview; MC-specific interface/K0 restrictions remain explicit.
ModelData normalizes ModelType and fingerprints it. ModelBuilder writes the selected
native ModelType and reports it in build summaries. WP1 rejects unsupported analysis
before any HTTP mutation: axisymmetric is continuum geometry/material transfer only,
and HSsmall staged analysis is not yet enabled even in plane strain.
This deliberately avoids applying the old plane-strain supports to a lab specimen.
The Material Quantity core rejects axisymmetric extrusion; no hidden volume conversion
or change to existing result units is introduced. No new backend/server is added.


## Current implementation: 0.14.0.1

Native Grasshopper geometry -> Region + Material -> Model -> Build Model -> Calculate -> PLAXIS Input / Output viewer
GeoHopper Connection --------------------------------------------^

GeoHopper executes inside Rhino 7 and talks directly to the encrypted remote scripting
HTTP API. There is no Python backend, exchange file or script to execute in PLAXIS.
HTTP request/response bodies still use JSON as the protocol format.

## Responsibilities

- ConnectionComponent: existing asynchronous title probe, plus transient endpoint settings.
- DefinitionComponents: material editors, Rhino-unit conversion, filled preview and assembly.
- ModelData: immutable, Rhino-independent material, region and model snapshots in SI units.
- Geometry2D: polygon validation, triangulation and positive-area overlap detection.
- BuildComponent: Manual button/background and synchronous Automatic execution, progress and input fingerprints.
- ModelBuilder: project ownership check, save policy, reset, command sequencing and saved run paths.
- PlaxisClient: encrypted transport and the public read-only connection probe.
- AnalysisData: immutable contacts, line forces, phase snapshots and mesh controls.
- AnalysisComponents: data editors and straight-curve conversion.
- AnalysisRunner: contact/load/mesh/phase preparation and guarded phase-by-phase solving.
- CalculateComponent: Manual/Automatic solve execution, progress and result-code status.
- ResultsData: immutable measurement requests/samples, provenance and pure derived metrics.
- ResultsReader: verified Input-to-Output handoff, scalar decoding and all-or-nothing reads.
- ResultsComponents: measurement editors, Manual/Automatic reader, chord rotation and quantities.
- VersionInfo: assembly and UI version metadata.

A gravity wall uses ordinary regions and materials. No wall-specific creation command or
model class exists. This foundation can also describe other 2D continuum models.

## Transfer lifecycle

1. Validate definitions locally without contacting PLAXIS.
2. Capture an immutable model/connection/folder/save-policy snapshot on a Manual rising edge or changed Automatic input identity.
3. Acquire the atomic PortJobs reservation for that local port.
4. Read Project.Title and require the deliberate GeoHopper:<model ID> marker.
5. Resolve a unique New file path or fixed Replace file path, release the managed Output
   project, then create a fresh project.
   Do not pre-save the old in-memory model or create model backups.
6. Configure m/N/s, plane strain and 15-Noded elements explicitly.
7. Initialize contour bounds, create materials and non-overlapping polygons.
8. Select returned objects by type; assign each returned Soil GUID its material GUID.
9. Apply semantic region names. If analysis is present, create contacts/loads, mesh,
   topologically sort phases, set full activation states/dry conditions/supports, then save.
10. Report success only after all commands succeed; issue a transient receipt for analysis
    models and release the port lock.
11. Calculate reacquires the same lock, verifies latest receipt, endpoint, title and filename,
    releases the managed Output project, solves phases parent-first and requires CalculationResult=1 for each before proceeding.
12. Save results and optionally open the final phase in Output. A failed phase stops descendants.
13. Issue a calculated-model receipt only after successful save. A new solve attempt
    invalidates the previous solve receipt; a new build invalidates both through its run ID.
14. Read Results validates receipt, Input file/title and phase result code, acquires the
    shared verified Output session (calling view only when needed), and uses its port.
15. Verify Output file/title/length unit and resolve the phase by its semantic name.
    Output phase GUIDs are independent; Identification text may include a name suffix.
16. Read Ux/Uy at validated interior points with getsingleresult and smoothing=False.
    Publish all samples together only after every scalar and the final file check pass.

Returned GUIDs are temporary handles, never durable model identities.
A failed native command stops the sequence. No automatic write retries are allowed.
PLAXIS operations are not transactional; after a failure the current project can be partial.
There is no automatic model backup or rollback. Replace file explicitly authorizes
overwriting its fixed target. The project-title guard still protects the open Input model.
The legacy BackupFile field remains empty for GH output compatibility.
Save mode and normalized base filename participate in the component result fingerprint.

## UI and data lifetime

ActionAutomation shares input identity, lifetime checks and port failure-pause handling.
Manual dispatches native work in the background, with UI progress/completion callbacks.
Automatic executes Build, Calculate and result reads synchronously inside SolveInstance:
SynchronousEvaluation runs the adapter on a worker without the caller's synchronization
context, then waits for completion. The automatic callback is a no-op; it never calls Rhino,
ScheduleSolution or InvokeOnUiThread. Output values are assigned before SolveInstance returns.
Automatic has no debounce, polling, deferred evaluation or latest-input queue. Unchanged
successful current snapshots may be reused; superseded build/solve receipts are reevaluated.
Rhino may be unresponsive during evaluation. Native HTTP timeouts still bound requests.
Do not synchronously wait for an old Manual job: an occupied port produces an explicit
failure without placeholder objectives. Finish Manual jobs before starting the optimizer.
The atomic PortJobs reservation protects Input and Output phase selection within this
process. A native failure pauses automatic work on the port before releasing it. Explicit
Manual -> Automatic recovery is required after inspecting PLAXIS. Missing or invalid
upstream receipts cannot produce numerical results. This does not itself guarantee that
Octopus stops its entire search on failed objectives; that behavior requires native testing.
Existing Mode labels, port indexes and GUIDs remain unchanged. Manual stays the default.
The new synchronous path addresses the installed Octopus evaluator's ComputeData ->
VolatileData sequence. The maintainer reported synchronous evaluation working; automated
tests alone do not validate an external optimizer or candidate/objective association.

Custom GH data are transient and regenerated from upstream components when a document
solves. They are not a file persistence format. Password panels still belong to the saved
GH document and must be removed before sharing it.

The Region component triangulates only for display and overlap checking. It transfers
the original polygon contour, not the display triangles, to PLAXIS.
Material colours affect Rhino preview only.

## Protocol and validation boundary

Blowfish-CBC, space padding, Base64 and reply-code checks follow the installed PLAXIS
wrapper. Empty or non-JSON HTTP-success acknowledgements are allowed only for the
environment endpoint. JSON responses still require decryption and reply-code validation.
Build errors include their operation stage; decoding failures also identify the endpoint,
Content-Type and decoding stage without exposing the response body.
Command success is checked in addition to HTTP success. Native command entries wrap
success, extrainfo and returnedobjects in a feedback object. Missing feedback is a
protocol error, not evidence that PLAXIS rejected the command (corrected in 0.2.0.1).

Automated tests use production C# with an isolated encrypted API double and the installed
vendor encryption module. This verifies protocol formatting and client sequencing,
not the actual PLAXIS geometry engine or license availability.
See tests/VALIDATION.md for the remaining live acceptance checks.

## Analysis scope and remaining packages

WP2 implements dry small-deformation gravity initialization and plastic construction.
Standard supports are explicit; arbitrary supports and hydraulic states are not implemented.
The selected construction history must be interpreted before comparing displacement values.
The receipt is an in-memory workflow guard, not a detector of all manual PLAXIS edits.

WP3 implements sampled continuum displacements and chord rotation, not a global maximum
or a rigid-body fit. Sampling coordinates refer to original geometry in the current
small-deformation workflow. Boundary points are rejected to avoid contact-side ambiguity.
The quantity component sums all geometric regions using a material ID, independently of
phase activation. It yields volume, not cost. Results need mesh/domain validation before
they can be used as trustworthy optimization objectives.

Output scalar replies observed in PLAXIS 2025.1 use returnedobjects with type JSON and
a numeric json field. Display text is never parsed as a numerical result. Legacy numeric
returnedvalues are accepted; missing, text, multiple or non-finite values are rejected.
This reader opens/selects Output but does not save, calculate or change model settings.
The shared lock only coordinates this Rhino process; external manual changes to the same
project's contents are not all detectable. Do not edit PLAXIS during a read.

No example model files or optimizer integration are distributed. Start the Input server manually; the result reader can open Output for the selected calculated phase.

## Structural plates (0.5.0.0)

PlateData.cs defines immutable, Rhino-independent PlateMaterialData and PlateData.
PlateComponents.cs creates those definitions and draws the Rhino line preview.
ModelData owns an optional plate list independently of AnalysisData so geometry-only
builds remain possible. ModelBuilder creates plate materials/features before meshing;
AnalysisRunner re-resolves GH_Plate_<ID> staged handles and applies complete phase states.

Plate materials and continuum materials have separate data types; invalid cross-wiring
is rejected in Grasshopper before contacting PLAXIS. Model fingerprints include all plate
geometry, material and phase activation inputs. No Python runtime backend is introduced.
Native commands/properties were checked against the installed PLAXIS 2D 2025.1 command
reference (PlateMat, plate and platemat); protocol doubles are not native acceptance.

## Excavation contacts and initial state (0.6.0.0)

PlateInterfaceComponent wraps InterfaceData with a plate ID/signature and one soil host.
The legacy constructor still describes two continuum regions. AnalysisData validates both
forms, permits matching opposite plate faces and checks complete phase snapshots. Segments
are normalized to source-plate direction, but native side markers require live inspection.

InitialStateRules restricts automatic K0 to filled rectangular domains with horizontal MC
layers. PhaseData stores an explicit initial method; old calls default to Gravity loading.
MeshData optionally lists plate IDs. ModelBuilder retains their returned geometric Line
handles; AnalysisRunner refines those Lines (not Plate features) before generating the mesh.
All new settings participate in immutable signatures and stale-result invalidation.

Reference checked: installed PLAXIS 2D 2025.1 refine command and Plate/Line objects;
[material property compatibility](https://bentleysystems.service-now.com/community?id=kb_article&sysparm_article=KB0108381).

## Axial elements (0.7.0.0)

AnchorData.cs holds Rhino-independent AnchorMaterialData and AnchorData. AnchorComponents.cs
provides the editors and line preview. Model owns optional anchors; Phase owns complete
anchor activation IDs. Optional plate references are validated geometrically and per phase.
Plate/soil/contact/anchor material names must not collide. Anchor signatures include EA,
spacing, geometry and references. Legacy models default to no anchors.

ModelBuilder creates anchors before contacts/mesh, assigns returned native objects and uses
GH_Anchor_<ID> names. AnalysisRunner resolves staged SourceFeature handles and disables
prestress adjustment explicitly. No automatic retries, optimizer loop or external backend
is introduced. The installed 2025.1 AnchorMat, NodetoNodeAnchor, anchormat and n2nanchor
references define EA [Force], LSpacing [Length] and the native property/command names.
The protocol tests do not replace native phase/property and structural-connectivity checks.

### Anchor staged properties (0.7.0.2)

After meshing, semantic anchor names resolve to SourceFeatures used for activation.
They do not expose AdjustPrestress. Apply setproperties to NodeToNodeAnchors once per
phase to configure generated cut elements. This collection-wide operation is intentional:
Build creates a fresh managed model and all supported anchors are unprestressed.
Future individual prestress support must resolve cut elements per source anchor.

## Structural results (0.8.0.0)

StructuralResultsData validates active source IDs, holds atomic snapshots and builds
pure preview vertices. StructuralResultsReader reuses the build/solve lock, receipt,
Input/Output identity checks and explicit view handoff. It resolves GH_Plate_<ID> or
GH_Anchor_<ID> in Output, enumerates cut parts using the installed Python wrapper's
list/count/sublist protocol, and reads aligned getresults node arrays per part.
It never assumes Input and Output GUIDs are equal or guesses a cut-element suffix.
Coordinates must lie on the original source segment. Arrays are finite, nonempty,
equal-length and bounded. All rows are committed only after final project verification.
StructuralResultsComponents provides two Manual/Automatic readers and a pure preview.

The supported result identifiers are Plate.X/Y/Ux/Uy/Nx2D/Q2D/M2D and
NodeToNodeAnchor.X/Y/N. Modern anchor N is force per anchor, not the legacy per-width
example. This workflow targets the installed 2025.1 version; there is no silent legacy
fallback. Protocol doubles do not establish native Output naming/schema compatibility.

References: installed scripting wrapper list protocol; Reference Manual 9.4.5/9.4.9;
[Output structural parts](https://bentleysystems.service-now.com/community?id=kb_article_view&sysparm_article=KB0108371);
[modern result names](https://bentleysystems.service-now.com/community?id=kb_article&sysparm_article=KB0107771).

### Structural result list handles (0.8.0.1)

getresults can return a listable object reference instead of a JSON numerical array.
The adapter uses its GUID with the native list/count/sublist protocol, reading at most
1000 items per slice and 200000 per field. Primitive numbers and JSON scalar list items
are validated with the same finite-array decoder. Truncated/failed slices invalidate
the complete snapshot. No model commands or source/phase selection rules are changed.

## Load extension (0.13.0.0)

LoadData carries either a straight distributed load or a concentrated point force. This
preserves the typed Model.Loads pipeline and phase load-ID namespace. Point definitions
include an explicit region or plate host for geometry/phase validation; native transfer
uses pointload and resolves its fresh SourceFeature by name after meshing, as for line loads.
LoadGlyphs is Rhino-independent schematic geometry. LoadPreviewComponent converts it to
Rhino units and accumulates all data iterations, clears on each solve, and respects standard
preview/selection controls. Display size is not part of LoadData or model fingerprints.

## Shared Output lifecycle (current behavior: 0.13.1.2)

OutputSession.cs owns process-local project records under the existing Input-port lock.
Records contain the calculation receipt, Output port and verified GeneralInfo GUID. All
three readers acquire this endpoint instead of calling view independently. Calculate's
optional view uses the same acquisition path. Reuse checks connection fingerprint, solve
identity, filename, title and GeneralInfo identity; each reader retains its unit/phase and
post-read provenance checks. Different phases use explicit phase handles, not GUI selection.

Release occurs after validating the Input target and before new-project creation or
recalculation. Native /environment {name:close,filename:""} is the vendor Server.close
operation, closing the project, not the global Output.close command. Confirmation requires
no loaded GeneralInfo, an empty filename, native HTTP 404 No active project on its
lookup, or an explicitly refused connection. After an acknowledged close, a different
active identity also releases the old session without closing the newly exposed project.
The same still-loaded project, authentication/protocol failure or timeout blocks replacement.
Identity changes before closing or reading remain errors.
No process scanning/killing or broad window closure occurs. Only the endpoint acquired by
GeoHopper is eligible for cleanup. A pre-existing window reused by native view is treated as
the managed project if its identity matches; other endpoints are never enumerated/closed.

Readiness checks are bounded and target the returned port. No automatic view retry or FEM
rerun hides failures. Successful calculation remains successful if optional Output opening
fails; the warning includes the diagnostic. Actual result readers still return no numeric
values after failure. The last Output project stays available until the next build/solve.
Records do not survive Rhino restart. Existing Output windows from earlier plugin versions
must be closed manually before testing; they are not retroactively owned.

GeoHopper-output.log in the saved model directory records UTC timestamps, solve IDs,
view feedback, reuse, cleanup and cleanup failures. Feedback is password-redacted and
bounded per entry; logging I/O failure does not fail an otherwise valid calculation.
This log is local diagnostic data, not an optimizer history or a tracked demo artifact.
Project close is intended to release loaded model resources. Whether PLAXIS also frees all
GDI/GUI allocations requires native observation; this change does not prove a vendor leak
fixed or guarantee constant process memory.
