# Component catalogue

## Virtual laboratory WP1 additions

**Model** appends `Model type` at input index 9 (tenth input), text, default `Plane strain`.
`Axisymmetric` interprets X as radius about X=0 and Y as axial coordinate. All region
points and the contour margin must remain at X >= 0. Existing inputs/GUID are unchanged.
Saved older Model instances that lack the new port may need replacement with a fresh
Model component and reconnection of the existing wires. Existing defaults remain plane strain.
In WP1, Axisymmetric rejects Mesh, Phases, Loads, Interfaces, Plates and Anchors.
Any model containing HSsmall also rejects Mesh/Phases. These are explicit release-scope
limits, not limitations of PLAXIS itself. Material Quantity supports only plane strain;
Region.Area is a geometric section area and is not axisymmetric volume.

### Material - HSsmall

Category: Materials. GUID: `7bcad175-64c1-40a3-9050-43efc55b136a`.
Output: `Material`, compatible with Region. No dedicated specimen
component is required. Colour affects preview only. Native family: `HS small`, Drained.

| Input index | Input | Default | Unit |
|---|---|---:|---|
| 0 | ID | LabSoil | text |
| 1 | E50ref | 30000000 | Pa |
| 2 | Eoedref | 30000000 | Pa |
| 3 | Eurref | 90000000 | Pa |
| 4 | nuUr | 0.2 | dimensionless |
| 5 | Power m | 0.5 | dimensionless |
| 6 | Reference pressure | 100000 | Pa |
| 7 | G0ref | 100000000 | Pa |
| 8 | gamma0.7 | 0.0001 | dimensionless (not percent) |
| 9 | Unit weight | 0 | N/m3 |
| 10 | Saturated weight | 0 | N/m3 |
| 11 | Cohesion | 1000 | Pa |
| 12 | Friction | pi/6 | rad |
| 13 | Dilatancy | 0 | rad |
| 14 | Failure ratio Rf | 0.9 | dimensionless |
| 15 | OCR | 1 | dimensionless |
| 16 | Colour | soil brown | display colour |

Defaults are synthetic, weightless-laboratory values, not field-soil recommendations.
All numbers must be finite. Stiffnesses and reference pressure must be positive;
Eurref >= E50ref and Eoedref; nuUr is 0..0.499, m is 0..1, 0 < Rf < 1, OCR >= 1.
The supported small-strain domain is Gurref <= G0ref <= 10 Gurref, where
Gurref = Eurref / (2(1+nuUr)); gamma0.7 is 1e-12..1. Zero small-strain enhancement
at G0ref=Gurref is allowed. Friction is positive and below pi/2; 0 <= psi <= phi.
Unit weights are nonnegative and saturated weight is at least unsaturated weight.
Numeric upper bounds and the Eurref ordering are conservative adapter scope checks.

Parameters are assigned explicitly without the rejected legacy `UseDefault` switch. K0nc is computed as
1-sin(phi), POP is zero and dilatancy cut-off is disabled. Other unexposed PLAXIS material
settings retain native defaults; no complete initial stress state or lab loading path is
created by this component. HSsmall is not accepted as an existing MC interface material.
See [WP1 joint test](VIRTUAL-LAB-WP1-TEST.md).


Current catalogue: **0.14.0.2**, 25 components. The version notes below explain
compatible additions; port tables and the Manual/Automatic section describe current behavior.
The maintainer reported the excavation demo working after 0.8.0.1. This is workflow
acceptance, not independent numerical validation. See [validation scope](../tests/VALIDATION.md).

Version 0.13.1.0 preserves every component, GUID and port. Calculate.Open Output keeps
its name: true opens immediately after calculation; false defers opening until a result
reader needs it. Calculate and all result readers share one verified Output project per
calculation. Build and recalculation release that managed project first. Already returned
GH result snapshots are not erased by cleanup; existing stale-receipt guards still apply.
See [Output lifecycle acceptance](OUTPUT-SESSION-TEST.md).


Version 0.13.0.0 adds **Point Load** under Loads. Inputs: ID, Point (Rhino units), Host,
Fx [N/m out of plane], Fy [N/m out of plane], Host type (Region/Plate), Preview size [m].
Output: Load, shared with Line Load at Model.Loads. Phase.Active loads uses the same IDs.
A region host contains the point; a plate host supports it on its segment. Activation
requires an active declared host. Coincident point loads must be combined.

Line Load appends optional Preview size [m] as input 6. Both load components directly
preview constant-length resultant arrows (default 0.75 m); zero forces draw no arrows.
Preview is independent of phase activation and never changes model identity. Existing
ports and GUIDs remain unchanged. See [joint test](POINT-LOAD-PREVIEW-TEST.md).


Version 0.8.0.0 adds Plate Results, Anchor Results and Plate Deformation Preview.
WP3 was accepted after 0.7.0.2; the maintainer reported WP4 working after 0.8.0.1. Existing GUIDs and ports
are unchanged. Follow [WP4-STRUCTURAL-RESULTS-TEST.md](WP4-STRUCTURAL-RESULTS-TEST.md).

Version 0.7.0.0 adds Anchor Material and Node-to-Node Anchor. Model appends optional
Anchors (input 9); Phase appends optional Active anchors (input 9). Existing port positions
and GUIDs are preserved. The maintainer subsequently accepted the WP2/WP3 workflow.
See WP3-STRUTS-TEST.md for the joint test sequence.

Version 0.6.0.0 adds Plate Interface and appends optional Phase.Initial method (input 8)
and Mesh Settings.Refine plates (input 4). Existing defaults, GUIDs and port positions
are preserved. The maintainer reported both WP1 and the subsequent WP2 workflow working. See WP2-EXCAVATION-TEST.md.

Version 0.5.0.0 adds Plate Material and Plate. Model appends optional Plates (input 8);
Phase appends optional Active plates (input 7). All existing GUIDs, ports and outputs
retain their order. The maintainer reported successful WP1 interactive testing.

Version 0.4.0.1 adds the supplied component icons. They are embedded in the plugin;
no external graphics folder is required at runtime. GUIDs, ports and categories are unchanged.

Compatibility fix 0.3.0.2: Build resolves staged SourceFeature handles after meshing
before applying phase activations. No changes to Grasshopper wiring are required.

Compatibility fix 0.3.0.1: Interface exports InterfaceStrengthDetermination=Manual
before Rinter, matching PLAXIS 2025.1. Existing ports and component identities are unchanged.

All components are under the **GeoHopper** tab. Material, Region and Model components
only produce definitions and previews. **Build Model** prepares the model; **Calculate**
runs its solver phases. Both are explicit actions.
Numeric material values are SI; geometry coordinates follow the Rhino document units.
Definitions are transient: keep their upstream components connected rather than
internalizing them into persistent generic parameters.

## GeoHopper Connection

Category: Connection. Nickname: GH Connect.
Existing input/output order and GUID are preserved; Connection is appended as output 4.

| Input | Default | Meaning |
|---|---|---|
| Host | localhost | Loopback only |
| Port | 10000 | PLAXIS Input scripting port, 1 to 65535 |
| Password | empty | Server password, 4 to 56 UTF-8 bytes |
| Connect | false | Button; read title once per false-to-true transition |

| Output | Meaning |
|---|---|
| Connected | Last read for the current settings succeeded |
| Info | Status or Project.Title |
| Error | English diagnostic |
| Connection | Validated local endpoint settings for Build Model |

Connection settings are available independently of the read button. Build performs its
own current-project check. Connected is not a continuous health check.
Two read requests each have a three-second timeout. Input changes invalidate old results.
Passwords are not serialized by GeoHopper; a connected GH text panel may still save them.
GUID: 5d6e1399-4f93-4f67-a7f7-23e4b7004dd2.

## Material - Linear Elastic

Category: Materials. Nickname: Elastic.
Creates a non-porous continuum material, suitable for an initial concrete representation.
It does not create a plate element or check concrete strength.

| Input | Default | Contract |
|---|---|---|
| ID | Concrete | Stable material ID |
| E [Pa] | 30000000000 | Young's modulus; positive |
| Poisson ratio | 0.2 | Dimensionless; 0 to 0.499 |
| Unit weight [N/m3] | 24000 | Nonnegative unit weight |
| Colour | Grey | Rhino preview only; no mechanical effect |

Output: Material. Only gammaUnsat is sent as the unit weight. No gammaSat assignment
is sent: PLAXIS treats this property as read-only for the non-porous material.
GUID: 84a71ed2-4b66-4ce5-972f-c35bab71ed01.

## Material - Mohr-Coulomb

Category: Materials. Nickname: MC Soil.
Creates a drained Mohr-Coulomb continuum material.

| Input | Default | Contract |
|---|---|---|
| ID | Soil | Stable material ID |
| E [Pa] | 20000000 | Young's modulus; positive |
| Poisson ratio | 0.3 | Dimensionless; 0 to 0.499 |
| Unit weight [N/m3] | 18000 | Unsaturated unit weight |
| Saturated weight [N/m3] | 20000 | At least the unsaturated weight |
| Cohesion [Pa] | 5000 | Nonnegative effective cohesion |
| Friction [rad] | pi/6 | About 0.5235987756 rad = 30 degrees |
| Dilatancy [rad] | 0 | Between zero and friction angle |
| Colour | Brown | Rhino preview only |

Output: Material. The adapter converts angles from radians to degrees for PLAXIS.
Defaults are demonstration values, not a validated site-specific material model.
Implementation bounds: E 1e-9 to 1e15 Pa; unit weights 0 to 1e9 N/m3;
cohesion 0 to 1e12 Pa; friction below pi/2 minus 1e-5 radians.
These broad input limits are not engineering suitability checks.
GUID: 84a71ed2-4b66-4ce5-972f-c35bab71ed02.

## Region

Category: Geometry. Nickname: Region.

| Input | Meaning |
|---|---|
| ID | Unique region ID; default Region |
| Contour | Closed straight-edge polyline in World XY, Z=0, in Rhino document units |
| Material | One GeoHopper Material output |

| Output | Meaning |
|---|---|
| Region | Immutable geometry/material definition in metres |
| Area [m2] | Cross-sectional area; numerically volume per metre of wall length |
| Colour | Material preview colour |

A shaded mesh is drawn automatically in Rhino; no Boundary Surfaces or Custom Preview
component is required. Upstream geometry previews can be hidden to avoid overlapping
displays. Selection uses Grasshopper's selection highlight; deselect to see material colour.
Colour is not currently transferred to PLAXIS or baked into Rhino objects.

Accepts 3 to 200 vertices, clockwise or counter-clockwise, including concave contours.
Rejects holes, curved edges, repeated vertices, self-intersections and backtracking edges.
Polygonize curves explicitly before connecting them.
Coordinates are limited to +/- 1e6 m. Vertex/planarity tolerance is 1e-7 m;
area must be at least 1e-10 m2. Use local coordinates suitable for geotechnical models.
None/custom Rhino unit systems are rejected. Use Top view for this XY section.
GUID: 84a71ed2-4b66-4ce5-972f-c35bab71ed03.

## Model

Category: Model. Nickname: Model.

| Input | Default | Meaning |
|---|---|---|
| ID | Model | Stable model identifier |
| Regions | required | One flattened list of all regions |
| Margin [m] | 0 | Extra contour bounds; must be zero for analysis |
| Interfaces | optional | Flattened Interface definitions |
| Loads | optional | Flattened Line Load and Point Load definitions |
| Phases | optional | Flattened Phase definitions |
| Mesh | optional | Mesh Settings definition |
| Plates | optional | Flattened Plate definitions; geometry-only builds are allowed |
| Anchors | optional | Flattened Node-to-Node Anchor definitions |
| Model type | Plane strain | Plane strain or Axisymmetric; appended at index 9 |

With optional analysis inputs disconnected, Build transfers geometry and materials only.
Any analysis input requires Mesh Settings and 2 to 30 phases. Analysis phases must have
exactly one initial phase, valid parents and no cycle. Model topologically sorts them.
Contact boundaries and load hosts are checked geometrically before transfer.

Outputs: Model and Info, including the required PLAXIS project title.
IDs must begin with a letter and contain at most 40 ASCII letters, digits or underscores.
Region IDs must be unique, case-insensitively. Materials sharing an ID must have identical
definitions, including colour; shared definitions are created only once.
Supports 1 to 100 regions. Interior overlap is rejected; shared boundaries and point
contacts are permitted. Do not place a wall inside an uncut soil rectangle.
Partition the soil around the wall into non-overlapping polygons.

The Axisymmetric label is translated to the native PLAXIS token `axisymmetry`.
Model type selects Plane strain or Axisymmetric; the element type remains 15-Noded.
Axisymmetric and HSsmall are geometry/material-only in virtual-laboratory WP1.
Geometry validation does not establish a physically valid calculation model.
GUID: 84a71ed2-4b66-4ce5-972f-c35bab71ed04.

## Build Model

Category: Model. Nickname: Build.

| Input | Default | Meaning |
|---|---|---|
| Model | required | One Model output |
| Connection | required | Connection settings output |
| Folder | Documents/GeoHopper/Runs | Absolute folder for saved models |
| Build | false | Button; one transfer on its rising edge |
| Save mode | New file | New file or Replace file (case-insensitive) |
| Base filename | empty | Filename only; empty uses Model ID; optional .p2dx suffix |
| Mode | Manual | Manual: rising Build button; Automatic: entry or changed valid inputs, synchronous |

| Output | Meaning |
|---|---|
| Success | True only for a completed transfer with the current inputs |
| Info | Progress or semantic region/material mapping |
| Project file | Saved completed model; empty after failure or changed inputs |
| Backup file | Deprecated compatibility output; always empty |
| Error | Failure diagnostic |
| Built model | Appended transient receipt for Calculate; empty without an analysis |

Mode was appended after Base filename in 0.10.0.0. Manual remains the default.
From 0.12.0.0, Automatic runs synchronously on changed valid inputs and ignores the Build
button. Entering Automatic evaluates the current snapshot once. No 500 ms delay or
latest-input queue remains. Finish any Manual job before starting Automatic. See the shared
action-mode contract below for calculation/result behavior and migration details.

Before the first build, deliberately open a new dedicated PLAXIS Input project and set
its **Title** to **GeoHopper:<Model ID>**, e.g. GeoHopper:WallDemo. Do not mark a valuable
existing project: the marker explicitly designates a project for replacement.
Use the command line below in that dedicated project if needed:

~~~text
setproperties Project "Title" "GeoHopper:WallDemo"
~~~

The builder reads this title before writing. A different or empty title is refused.
For an accepted project, it starts a new project without saving its previous in-memory state,
sets units to m/N/s, creates materials/polygons, assigns materials, adds stable names
GH_R_<region ID> and GH_P_<region ID>, and saves the completed model using the selected mode.

- **New file:** `<base>_<UTC yyyyMMdd_HHmmss_fff>_<8 hex characters>.p2dx`.
  Each build has a separate path; earlier runs remain.
- **Replace file:** `<base>.p2dx`. The explicitly selected target is overwritten if present,
  or created if absent. There is no timestamp, random suffix or automatic backup.

The base defaults to Model ID. Folder paths belong in Folder, not Base filename.
Invalid Windows filenames and reserved device names are rejected before contacting PLAXIS.
Replace file always uses the specified fixed path; it does not search for the latest
New file run. Switching modes leaves existing timestamped runs in place.
Calculate saves its results to the same path returned by Build.

With analysis inputs, Build also creates contacts/loads, generates the mesh and prepares
all dry phases before the final save. It does not run the solver. A contact creates an
additional material copy named GH_Contact_<ID>.

Each press rebuilds the entire managed model. Unsaved manual edits are discarded;
manual changes are not merged into the new model. Neither mode creates `_before` files. Do not edit PLAXIS during a build.
The target check is a local workflow guard, not a cross-application lock.
Only one GeoHopper build or calculation per local port runs at a time in this Rhino process.
Requests have a 60-second timeout; writes are never retried automatically.
Version 0.2.0.1 reads native command results from their feedback envelope and reports
malformed replies separately from actual PLAXIS command failures.
Version 0.2.0.2 accepts non-JSON environment acknowledgements and includes the failing
build stage in Error. Share the full Error text when diagnosing a failed transfer.
After a failed build, a partial model may remain open. Inspect PLAXIS before retrying. A failed save is not rolled back automatically. Success means transfer/save completed, not that an FE analysis ran.

Changing inputs clears the visible old success and paths. Changes made during a build
do not alter its captured input snapshot. Press Build again after it finishes.
Connect one model and one connection, not a data tree of multiple jobs.

Migration in 0.9.0.0: the two inputs are appended after Build; existing input and output
indexes and the component GUID are unchanged. Defaults preserve unique output filenames,
but the former pre-build backup behavior is removed. Backup file is retained empty.
If a saved GH component does not show the new inputs, insert a fresh Build Model component
and reconnect its existing wires. Test saved-document migration interactively.
GUID: 84a71ed2-4b66-4ce5-972f-c35bab71ed05.

## Interface

Category: Geometry. GUID: 84a71ed2-4b66-4ce5-972f-c35bab71ed06.

| Input | Default / contract |
|---|---|
| ID | Contact |
| Line | Required open straight World-XY curve, in Rhino units |
| Region A | Wall; first adjacent region ID |
| Region B | BaseSoil; second adjacent region ID |
| Soil material | Required drained MC Material |
| Positive side | True; False selects a negative interface |
| Rinter | 0.67; range 0.01 to 1 |

Output: Interface. The segment must lie on one straight boundary edge of both regions.
Overlapping contact segments are rejected. Region A/B do not determine the interface side.
Inspect the native side markers: coincident geometry may retain an existing line direction.
A custom contact material copies the supplied soil properties, sets InterfaceStrengthDetermination
to Manual, Rinter to the input, TensionCutOff=True, TensileStrength=0 and GapClosure=True.
Its source soil is unchanged. This release does not model hydraulic contact properties.

## Line Load

Category: Loads. GUID: 84a71ed2-4b66-4ce5-972f-c35bab71ed07.

| Input | Default / contract |
|---|---|
| ID | Surcharge |
| Line | Required open straight World-XY boundary curve, Rhino units |
| Region | Backfill; host region ID |
| qx [N/m] | 0; signed global horizontal line force |
| qy [N/m] | -10000; signed global vertical line force |

Output: Load. Uniform distribution, on a one-metre out-of-plane strip.
Each component is bounded to +/- 1e12 N/m. Negative qy is downward.
Pressure in Pa has the same numerical value only for the specified one-metre strip.
The segment must lie on its host boundary. Overlapping load segments are rejected.
A phase activates the load only if the host region is active.

## Phase

Category: Analysis. GUID: 84a71ed2-4b66-4ce5-972f-c35bab71ed08.

| Input | Default / contract |
|---|---|
| ID | Initial |
| Parent | Empty for the one initial gravity phase; otherwise a phase ID |
| Active regions | Required full list of active region IDs |
| Active interfaces | Optional full list of active contact IDs |
| Active loads | Optional full list of active load IDs |
| Reset displacements | False; explicitly resets at the start of a non-initial phase |
| Active plates | Optional full list of plate IDs; omitted plates are inactive |
| Initial method | Gravity loading (default) or K0 procedure; initial phase only |
| Active anchors | Optional full list of anchor IDs; omitted anchors are inactive |

Outputs: Phase and ID. Use the ID output as a later phase's Parent.
Lists are complete snapshots; omitted objects are inactive. They are not incremental lists.
The initial phase permits no contacts, loads, plates, anchors or displacement reset. It uses the selected Initial method;
all later phases use Plastic. Region contacts require both adjacent regions. Plate contacts
require their named soil region and plate active; omit contacts facing excavated soil.
Every phase has dry soil conditions and standard plane-strain supports (bottom fixed in
both directions; vertical sides fixed horizontally; top free). Margin must be zero.
Reset removes displacement history at phase start, not the inherited stress state.
Groundwater, consolidation, safety and custom boundary controls are not exposed.
K0 is restricted as documented below; leave Initial method at its default on child phases.

## Mesh Settings

Category: Analysis. GUID: 84a71ed2-4b66-4ce5-972f-c35bab71ed09.

| Input | Default / contract |
|---|---|
| Element size [m] | 0.5; 0.001 to 10000 m, not exceeding model extent |
| Refine regions | Optional region-ID list |
| Refinement passes | 1; integer 0 to 3 |
| Refine plates | Optional plate-ID list; refines their geometric lines before meshing |

Output: Mesh. Uses native meshd with enhanced refinement and absolute metres, independent
of Rhino document units. Each pass requests refine on the selected region polygons.
No refinement is requested when both ID lists are empty. This is not a mesh-convergence check.

## Calculate

Category: Analysis. GUID: 84a71ed2-4b66-4ce5-972f-c35bab71ed10.

| Input | Default / contract |
|---|---|
| Built model | Required current Build Model receipt |
| Connection | Same endpoint settings used for the build |
| Calculate | Button; rising edge starts one job |
| Open Output | True; opens final phase after all phases succeed |
| Timeout [min] | 30; 1 to 180 minutes per request |
| Mode | Manual (default) or Automatic; appended after Timeout |

| Output | Meaning |
|---|---|
| Success | Every phase has native CalculationResult=1 and results were saved |
| Info | Current phase/progress, completion or Output-opening notice |
| Phase status | Per-phase OK or failure information |
| Project file | Prepared/calculated file; this path alone does not mean success |
| Error | Failure diagnostic, with phase/stage context |
| Calculated model | Appended in 0.4.0.0; successful solve receipt for Read Results |

Calculates parent-first, stops at the first unsuccessful phase and exposes native LogInfo.
No automatic retries. Output-opening failure does not invalidate a completed calculation;
Info then instructs the user to open Output manually.

The receipt is not serialized. A later accepted build on the same port invalidates it,
including if that later build fails. Calculation verifies latest run, endpoint settings,
project title and saved filename. Do not modify the open model manually between Build and
Calculate: this guard does not detect every edit to the same project.
Changing model inputs clears the current Build output; rebuild before calculating.
A timeout invalidates the receipt; inspect PLAXIS, which may still be calculating,
before starting a new build. The lock is per Rhino process, not cross-application.

## Result Point

Category: Results. GUID: 84a71ed2-4b66-4ce5-972f-c35bab71ed11.

| Input | Contract |
|---|---|
| ID | Unique measurement ID; default Top |
| Region | Host region ID; default Wall |
| Point | Finite World-XY point, converted from Rhino document units to metres |

Output: Result point. Does not contact PLAXIS. Read Results checks strict polygon
interior and region activation. Boundary points within 1e-7 m are rejected; use an
interior point comfortably clear of contacts. Recompute after changing Rhino units.

## Read Results

Category: Results. GUID: 84a71ed2-4b66-4ce5-972f-c35bab71ed12.

| Input | Contract |
|---|---|
| Calculated model | Current successful Calculate receipt |
| Connection | Same Input connection used for the analysis |
| Phase | Phase ID; empty selects the last prepared phase |
| Points | Flattened list of 1 to 100 Result Point definitions with unique IDs |
| Read | Button; rising edge starts one read, never a calculation |
| Mode | Manual (default) or Automatic; appended after Read |

| Output | Contract |
|---|---|
| Success | True only if all points and provenance checks succeeded |
| Info | Progress and selected phase |
| Samples | Immutable samples for Chord Rotation |
| IDs | IDs aligned with every numerical list |
| Ux [m] | Horizontal displacement; right positive |
| Uy [m] | Vertical displacement; up positive |
| Magnitude [m] | sqrt(Ux^2+Uy^2) at each point; not a region maximum |
| Settlement [m] | -Uy; down positive |
| Error | Diagnostic; failed reads produce no partial numerical outputs |

Read opens/selects the chosen phase in Output, discovers its server port and uses the
same credentials. No manual Output connection is needed. It verifies Input/Output file,
title, Output metre units and phase identity. Input requests time out after 60 seconds;
Output requests after 30 seconds. Retry explicitly after inspecting a timeout.
Coordinates are original geometry coordinates; the reader uses the phase's final saved
step and unsmoothed continuum interpolation. Concrete regions use Soil.Ux/Uy like other
continuum materials. Reset-displacement history is retained; no baseline subtraction is
performed. New builds or solve attempts invalidate old receipts. Changes to reader inputs
hide previous results. Receipts do not persist across Rhino restarts: Build/Calculate again.
External edits to the same project are not fully detectable; leave PLAXIS unchanged while reading.

## Chord Rotation

Category: Results. GUID: 84a71ed2-4b66-4ce5-972f-c35bab71ed13.

Inputs: Samples (list), Point A (ID, default Base), Point B (ID, default Top).
Outputs: Rotation [rad], Absolute rotation [rad].
Both IDs must occur exactly once, in the same snapshot, phase and region. Coincident
points and collapsed deformed chords are rejected. The signed angle is
atan2(cross(original chord, deformed chord), dot(original chord, deformed chord)),
positive counterclockwise. This measures two-point orientation change, not a rigid-body
fit, local material rotation or maximum rotation across the whole wall.

## Material Quantity

Category: Results. GUID: 84a71ed2-4b66-4ce5-972f-c35bab71ed14.

Inputs: Model (validated definition), Material (ID, default Concrete), Length [m]
(default 1; positive, up to 1e6 m).
Outputs: Section area [m2], Volume per length [m3/m], Volume [m3].
Sums all model regions with the selected material, irrespective of phase activation.
For plane-strain extrusion, area and volume per metre are numerically equal; total
volume is area times Length. This pure geometric quantity does not require calculation.
Use the same Model that feeds Build; changing geometry requires Build/Calculate/Read
before comparing the new quantity to updated deformation results. No cost is inferred.

## Later work

Interactive WP3 acceptance, mesh/domain checks and result interpretation precede
optimizer synchronization and additional structural primitives.

Stable library GUID: e3f53ab2-26c7-47ed-ae5c-315c4ea5830c.

## Plate Material

Category: Materials. GUID: 84a71ed2-4b66-4ce5-972f-c35bab71ed15.

| Input | Default | Meaning |
|---|---|---|
| ID | WallPlateMaterial | Stable plate material ID; distinct from continuum/contact material IDs |
| EA [N/m] | 12000000000 | Positive axial stiffness per metre out of plane |
| EI [N m2/m] | 160000000 | Positive bending stiffness per metre out of plane |
| Poisson ratio | 0.2 | Dimensionless, 0 to 0.499 |
| Weight [N/m/m] | 9600 | Nonnegative weight per plate length per out-of-plane metre |
| Prevent punching | True | Explicit native PLAXIS option; assess its suitability |
| Colour | Grey-blue | Rhino preview only |

Output: Plate material. This is an isotropic elastic `PlateMat`, not a `SoilMat`.
The adapter uses MaterialType=Elastic, Isotropic=True, EA1, EI, StructNu, w and
PreventPunching. EA2 and the equivalent thickness are not independently assigned.
Defaults represent a simple 0.4 m rectangular section with E=30 GPa and gamma=24 kN/m3;
they are illustrative, not a validated design. No strength, orthotropy, prestress or
plastic capacity is exposed. Shared IDs require identical definitions including colour.

## Plate

Category: Structures. GUID: 84a71ed2-4b66-4ce5-972f-c35bab71ed16.

| Input | Meaning |
|---|---|
| ID | Unique plate ID, default WallPlate |
| Line | One open straight line in World XY, Z=0, in Rhino document units |
| Plate material | Plate Material output; continuum materials are rejected |

Outputs: Plate, ID (for Phase Active plates), Length [m]. The line preview uses the
material colour; selection uses green. Hide the upstream line preview if it overlaps.
The line is a structural reference line, not a rendered thickness or concrete volume.

Connect all plates as a flattened list to Model.Plates. Up to 100 plates are supported.
IDs are case-insensitively unique. Collinear overlap is rejected; meeting endpoints and
crossing lines are allowed, subject to native meshing. Endpoints must be within the
model contour. This bounds check does not prove soil support or structural stability.
A plate does not remove soil, cut a concrete volume out of the region, create an
interface, or establish a hydraulic boundary. Use Plate Interface to define optional segmented soil contacts.

Build creates each shared plate material once, assigns each returned Plate object,
and names it GH_Plate_<ID>. After meshing it resolves staged handles by these names.
Every phase first deactivates all plates and then activates exactly its Active plates.
Install plates in a non-initial phase. Existing phases with no plate input keep all
plates inactive. Existing Read Results/Material Quantity still address continuum regions,
not plate displacements, stiffness-based volumes or structural forces.

See [the WP1 acceptance guide](WP1-PLATES-TEST.md) before using the new workflow.

## Plate Interface

Category: Geometry. GUID: 84a71ed2-4b66-4ce5-972f-c35bab71ed17.

| Input | Default / meaning |
|---|---|
| ID | PlateContact; unique among all interfaces |
| Plate | Source Plate definition; must match the same ID/definition in Model.Plates |
| Segment | Straight Rhino XY curve on the plate and one soil region boundary |
| Soil region | Adjacent soil region ID |
| Soil material | Drained MC source for a separate interface material |
| Positive side | True; native positive or negative face, inspect in PLAXIS |
| Rinter | 0.67; allowable input 0.01 to 1 |

Outputs: Interface (connect to Model.Interfaces), ID (for Phase.Active interfaces).
Segment direction is normalized to the source plate. This does NOT establish the native
side: coincident pre-existing lines may retain a different native direction. Inspect the
positive/negative markers and ensure they face the named soil BEFORE calculating.
There is no automatic side detection or side-to-region geometric certification.

Split contacts at every soil/excavation boundary. Where both faces overlap, use identical
segment extents, the same plate and opposite native sides. Same-face or partially matching
overlap is rejected. Two-region Interface behavior remains unchanged. Contacts are not
silently auto-activated/deactivated: each Phase specifies the full active-ID list. Keeping
a contact active with its soil removed or plate inactive is rejected before any API writes.
Custom interface material creation retains the existing drained MC/Rinter/gap-closure rules.

## Initial method and K0 scope

Initial method accepts exactly `Gravity loading` (legacy default) or `K0 procedure`.
Set K0 only on the phase whose Parent is empty. All child phases remain Plastic; their
Initial method input must remain the default. The initial phase has no active structures,
interfaces or loads and cannot reset displacements.

The first K0 implementation is dry, drained MC with automatic K0 determination. All soil
regions must initially be active and fill an axis-aligned rectangle without holes/steps.
Each partition must be rectangular; at each elevation material properties must be laterally
uniform. Horizontal layers with different materials are allowed. These deliberately narrow
checks do not certify geological suitability or equilibrium. Slopes, lateral material
changes, non-rectangular partitions and initially excavated regions are rejected in K0 mode.

The builder explicitly sets soil K0Determination=Automatic and initial DeformCalcType to
K0 procedure. Custom K0, overconsolidation history and groundwater controls are not added.
For other geometries retain Gravity loading and assess its applicability independently.

## Anchor Material

Category: Materials. GUID: 84a71ed2-4b66-4ce5-972f-c35bab71ed18.

| Input | Default | Contract |
|---|---|---|
| ID | StrutMaterial | Unique material ID, distinct from soil/plate/generated contact material IDs |
| EA [N] | 2100000000 | Axial rigidity per individual anchor, positive, finite |
| Spacing [m] | 3 | Out-of-plane distance between anchors; 1e-6 to 1e6 m |
| Colour | Blue-grey | Rhino preview only |

Output: Anchor material. Native AnchorMat with MaterialType=Elastic, EA and LSpacing.
EA is NOT per metre of wall and is NOT a spring stiffness [N/m]. For E=210 GPa and
A=0.01 m2, EA=2.1e9 N. The element spring stiffness is EA/L; PLAXIS applies out-of-plane
spacing separately. Defaults are illustrative, not a selected steel section or design.
This elastic model allows tension and compression; it has no capacity limits, buckling,
prestress, connection slip or bending. It is not a compression-only strut formulation.

## Node-to-Node Anchor

Category: Structures. GUID: 84a71ed2-4b66-4ce5-972f-c35bab71ed19.

| Input | Contract |
|---|---|
| ID | Unique anchor ID; default Strut1 |
| Line | One open straight World-XY curve, in Rhino document units |
| Anchor material | Anchor Material output; other material types are rejected |
| Start plate | Optional plate ID at the line start; blank disables this check |
| End plate | Optional plate ID at the line end; blank disables this check |

Outputs: Anchor, ID (for Phase.Active anchors), Length [m]. Material-coloured line preview.
At most 100 anchors. IDs are case-insensitively unique. Overlapping collinear anchors,
conflicting shared material definitions and endpoints outside the model contour are rejected.
Named attachment plates must exist and contain the corresponding endpoint. The adapter
never snaps points or introduces rigid links. Reversing the line requires reversing the
start/end plate references. If an attachment is declared, that plate must be active in
every phase in which the anchor is active. Blank references allow generic usage but do
not certify support, connectivity or structural stability.

Build creates/deduplicates AnchorMat sets, assigns returned NodeToNodeAnchor objects and
names them GH_Anchor_<ID>. After meshing it re-resolves staged handles. Every phase starts
with all anchors inactive and then activates exactly Active anchors. AdjustPrestress is
explicitly False in every phase. The initial phase cannot activate anchors. Geometry-only
builds without phases remain possible. No anchor forces are returned to Grasshopper yet;
inspect PLAXIS Output until the structural-results package is implemented.

## Plate Results

Category: Results. GUID: 84a71ed2-4b66-4ce5-972f-c35bab71ed20.

Inputs in order: Calculated model, Connection, Phase (empty = final phase), Structure ID,
Read (button), Mode (Manual by default, or Automatic). Mode is appended after Read. Phase and ID refer to the immutable calculated model; the plate must be active.
Outputs in order: Success, Info, Results, Parts, X [m], Y [m], Ux [m], Uy [m],
N [N/m], Q [N/m], M [N m/m], Error.

Rows are ordered along the input line from start to end, not by global Y. Duplicate
nodes and separate cut parts are retained, including possible force discontinuities.
All numeric lists share row indices. No averaging or envelope calculation is performed.
PLAXIS local force signs are retained; the source-line ordering does not redefine signs.
Results is a complete transient snapshot for Plate Deformation Preview.

## Anchor Results

Category: Results. GUID: 84a71ed2-4b66-4ce5-972f-c35bab71ed21.

Inputs: Calculated model, Connection, Phase, Structure ID, Read (same order as Plate Results).
Outputs: Success, Info, Results, Parts, X [m], Y [m], Anchor force [N],
Force per width [N/m], Error.

Reads modern ResultTypes.NodeToNodeAnchor.N, not the pre-2024.1 AnchorForce2D alias.
Native N is the force per individual anchor. Force per width = N / spacing from the
calculated model. Do not multiply the native force by spacing. Native nodal rows are
retained, not summed; two equal endpoint values do not mean two anchors.

Both readers reuse the Input connection to open the selected phase in Output. Each Read
is explicit; a changed solve, phase, ID or connection invalidates the displayed cache.
Reads are serialized with Build/Calculate and other readers. Press readers sequentially.
Failure returns no snapshot or partial numerical lists. Structural reads require m/N
Output units and a successful calculated-model receipt. No optimizer is included.

## Plate Deformation Preview

Category: Results. GUID: 84a71ed2-4b66-4ce5-972f-c35bab71ed22.
Inputs: Results (Plate Results snapshot), Display factor (default 100, range 0 to 1e6).
Outputs: Original curves, Deformed curves, Info.

Converts SI coordinates and displacements into Rhino document units. Each native part
produces a separate polyline. Coincident nodes with matching displacements are collapsed
for display only; conflicting displacements are rejected. Polylines connect native nodes
and do not interpolate FE shape functions. Scaling is visual and never modifies values.
Use Grasshopper Custom Preview to colour the two curve outputs independently.

## Shared action modes (0.12.0.0)

Build Model, Calculate, Read Results, Plate Results and Anchor Results have exactly two
modes. Manual (default) uses a rising button edge and runs in the background. Automatic
ignores buttons and completes each changed valid snapshot in the current GH evaluation,
returning results before the next component evaluates. No new ports or components are added.
Calculate and readers retain Mode at index 5; Build retains Mode at index 6.

Calculation identity includes build ID, connection, timeout and Open Output; reader identity
includes solve ID, phase and points/structure. Unchanged current successes can be reused.
An unchanged cached build/solve that was superseded by another job is evaluated again.
All actions share atomic port exclusion, including Output phase selection. Automatic never
waits for a previous Manual job that may need UI callbacks: finish it first. Busy or paused
connections fail explicitly, without later queued work or numerical placeholders.
Native failure pauses automatic work on that connection. Inspect PLAXIS, then switch
Manual -> Automatic to recover. Invalid definitions and stale upstream receipts return no
numerical results. This is not an automatic whole-search stop command to Octopus.

Migration from 0.11.0.0: Automatic is now synchronous; the former 500 ms debounce, polling
and latest-input scheduling are removed. Rhino may be unresponsive during each evaluation;
progress updates are not marshalled to the blocked UI. For interactive geometry editing,
use Manual, then switch to Automatic when ready. Save settings persist and may execute on
reopening an enabled GH file. Use Automatic throughout the connected optimization chain;
do not mix in a Manual downstream step and expect Octopus to wait for its button.
See docs/SYNCHRONOUS-AUTOMATIC-TEST.md for native acceptance.


Output lifecycle correction (0.13.1.1): Output can keep its HTTP server alive with
no loaded project. The verified native response `404 No active project` on
GeneralInfo lookup means closed, not a connection failure. Other HTTP errors
remain failures. Automatic execution still waits synchronously for each operation.


Output lifecycle 0.13.1.2: A different active identity after an acknowledged close
releases the old session without closing the newly exposed project. Identity changes
before closing or reading still fail. Regression tests cover file, title and GUID
changes after close, next-variant results and exactly one close. The native log showed
a successful close followed by changed identity; whether an older project became active
is inferred, not directly observed. Confirm with a short native optimization run.
