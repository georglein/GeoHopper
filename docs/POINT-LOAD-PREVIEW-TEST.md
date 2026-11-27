# Point loads and schematic load previews (current target: 0.13.1.2)

## Scope

Point Load creates a static global XY force with zero applied moment. It shares the
existing Model.Loads input and Phase.Active loads IDs with Line Load. No Evaluate,
preview-only, or separate point-load assembly component is added. Existing component
GUIDs, existing port order, Manual/Automatic scheduling and Output behavior remain intact.

## Inputs and units

Point Load: ID, Point, Host, Fx [N/m], Fy [N/m], Host type, Preview size [m].
Host type defaults to Region; Plate is also accepted (case insensitive).
A region point must lie in or on its region. A plate point must lie on its plate.
The declared host must be active whenever the load is active. Host is an explicit
validation reference; PLAXIS connects the force by geometry, not by a host-name property.
At shared nodes this does not isolate the force from other connected elements.
Point and line load IDs share one namespace. Coincident point loads must be combined
into a single resultant definition. Mixed point/line loads at the same location are allowed.

Coordinates follow Rhino document units and must lie in World XY. Forces are numeric SI
inputs independent of document units. Plane-strain point forces are per metre out of
plane: 10 kN/m is entered as 10000 N/m and passed as 10000 in the N/m/s project.
This is not a discrete three-dimensional column force without a width conversion.
Positive Fx is right and positive Fy is up. The native command uses Fx, Fy and M=0.
No dynamic load or point moment input is included in this release.

Line Load retains its five existing inputs and appends optional Preview size [m].
Both preview sizes default to 0.75 m. Changing size affects display only, not the model
fingerprint or PLAXIS calculations. Use the Grasshopper component Preview toggle to hide it.

## Joint Grasshopper test

1. Open the existing working demo after installing the current tested plugin. Set the execution chain to
   Manual before editing. Existing Line Load components should show seven golden arrows
   and a connecting rail. Arrow tips lie on the line. No labels or magnitude scaling appear.
2. Add GeoHopper > Loads > Point Load. Connect an XY point on the concrete wall top or
   a point on a plate. Enter a unique ID such as WallHeadForce and the exact host ID.
   Leave Type=Region for continuum concrete; set Type=Plate for a plate wall.
3. Set Fx=1000 and Fy=0. Check the arrow points right and ends at the application point.
   Set Fx=-1000 and check it reverses. Set Fx=0 and Fy=-10000 and check it points down.
   Increase the magnitude by ten: the arrow length must stay unchanged. Both zero means
   no arrow. Change Size to 1.5: the displayed arrow doubles without changing the force.
4. Merge the new Load output with any existing Line Load outputs into Model.Loads;
   flatten that input. Add WallHeadForce to the desired child phase's Active loads list.
   Keep loads absent from Initial. A later child phase omitting this ID deactivates it.
5. Build manually into a dedicated test file. In PLAXIS Structures inspect the point
   coordinates, force components and zero moment. Check the N versus kN display prefix.
   In Staged construction verify inactive Initial, active loaded phase, inactive removal.
   Calculate and verify successful phases. These steps require native user acceptance.
6. For a plate host, verify the plate is active in the loaded phase and the point actually
   connects to the intended plate in the generated mesh. A point off its host or an inactive
   host should produce a Model validation error before any native build is started.
7. Test list inputs with unique IDs: every load should preview. Hide/re-enable component
   preview and check no ghost arrows remain after changing/removing loads. Check Top view
   and Zoom Extents include arrow tails. Selected loads use the selected green colour.
8. Check equivalent geometry in metre and millimetre documents: the same physical position
   and 0.75 m arrow must result after recomputing. Numeric forces must not change.

The preview shows definitions, not the active state of a selected phase. Its arrow direction
is the resultant of Fx/Fy (or qx/qy), not separate component arrows. It is not an FE result.

## Evidence and limits

Automated tests check mixed-load transfer through the encrypted protocol fixture, staged
handle resolution, activation/deactivation, creation failure, host validation, duplicate IDs,
signed SI values, model fingerprint changes, and schematic glyph directions/lengths.
The fixture does not execute PLAXIS geometry/meshing or render a live Rhino viewport.
Native transfer and visual acceptance remain pending until the joint test above.
Native syntax was checked against the installed PLAXIS 2D 2025 command reference;
plane-strain interpretation follows Reference Manual 2025.1, section 5.3.1.
