# SI units and coordinates

## Axisymmetric and HSsmall WP1 (0.14.0.0)

Axisymmetric X is radial distance in metres and must be nonnegative, including the
contour margin; Y is axial position. Rhino-to-SI conversion is unchanged. Region.Area
is meridional polygon area [m2], not volume per metre for axisymmetric interpretation.
Material Quantity rejects axisymmetric models until a revolved-volume contract exists.

HSsmall stiffnesses, pRef and cohesion are Pa; weights are N/m3; phi/psi are radians
converted to degrees only in native commands. gamma0.7 is dimensionless: 0.0001 means
0.01%, not 0.0001%. It is a shear-strain parameter, not imposed axial strain.
The zero-weight defaults describe an idealized laboratory material; native triaxial
boundaries, confinement and strain histories are not implemented in WP1.


WP3 results are always metres and radians, regardless of Rhino display units.
Ux is right-positive, Uy up-positive, Settlement=-Uy down-positive. Chord rotation
is counterclockwise-positive. Magnitude is sampled sqrt(Ux^2+Uy^2), not a field maximum.
Result Point geometry is converted from Rhino units to metres at definition time.
Material Quantity reports m2, m3/m and m3; its Length input is explicitly metres.
Volume per metre is numerically equal to area for plane-strain extrusion.

Canonical data uses SI base/derived units. Numeric physical inputs are already in their
labelled units; only Rhino geometry coordinates are converted from document units.

| Quantity | Canonical unit | Example |
|---|---|---|
| Length, displacement | m | 5 mm = 0.005 m |
| Area | m2 | Section area |
| Volume | m3 | Requires an explicit out-of-plane length |
| Volume per wall length | m3/m | Numerically equal to section area |
| Force | N | 10 kN = 10000 N |
| Line force | N/m | Native line-load components on a one-metre out-of-plane strip |
| Stress, pressure, elastic modulus | Pa = N/m2 | 20 MPa = 20000000 Pa |
| Unit weight | N/m3 | 18 kN/m3 = 18000 N/m3 |
| Mass density | kg/m3 | Not the same as unit weight |
| Time | s | Explicitly configured at the PLAXIS boundary |
| Angle, rotation | rad | pi/6 rad = 30 degrees |
| Poisson ratio, interface factor | 1 | Dimensionless |

## Implemented boundaries

Region reads the active Rhino document units and converts XY coordinates to metres once.
It rejects undefined/custom units and geometry outside World XY, Z=0 (tolerance 1e-7 m).
Rhino X maps to PLAXIS x; Rhino Y maps to PLAXIS vertical y.
Use Top view. There is no arbitrary model-plane input in WP1.
Preview vertices are converted back to Rhino units for correct display.
After changing Rhino document units, recompute the GH definition and check its dimensions.

Material values and Model.Margin do not depend on Rhino document units.
Region.Area always reports m2, including when the Rhino document uses millimetres.

Build explicitly configures PLAXIS UnitLength=m, UnitForce=N, UnitTime=s before creating
materials. E, cohesion and unit weights are therefore transmitted without a prefix change.
Friction/dilatancy angles are converted from radians to degrees at the command boundary.
Do not type 30 into Friction [rad]; use pi/6 or a Degrees-to-Radians conversion.

## Two-dimensional interpretation

The model is plane strain. A concrete section of area A m2 represents A m3 of concrete
per metre of out-of-plane wall length. Total volume needs an explicit wall length.
Area alone is not a completed cost objective.

Line Load uses qx/qy in N/m, matching the installed native LineLoad property reference.
For a one-metre out-of-plane strip, pressure p [Pa] multiplied by 1 m gives q [N/m],
so a 10 kPa surcharge becomes 10000 N/m. Integrated force applies to that strip.
Do not interpret a total wall force as q. Directions are global XY; negative qy is down.
Mesh Settings uses metres directly and calls meshd; it does not use relative coarseness.
WP3 displacement extraction returns metres and verifies Output.UnitLength before reading.
Hydraulic conductivity, if added, will use m/s. Signed loads must retain their direction.

## Live unit acceptance

Before accepting WP1, compare equivalent 2 m by 4 m contours in metre and millimetre Rhino
documents: both must report 8 m2 and produce 2 m by 4 m geometry in PLAXIS.
Inspect transferred material values with PLAXIS configured in N/m:
E=30000000000 Pa and gamma=24000 N/m3 for the default concrete.
The equivalent kN/m display, if manually selected later, is E=30000000 kPa and
gamma=24 kN/m3. A display-unit change is not a change in material stiffness.
The user confirmed the WP1 geometry/material checks after correcting Rhino units and
recomputing GH. The user subsequently accepted WP2 Build/Calculate. WP3 point readings
were verified via C# against the existing Output model. Later joint tests confirmed the
results workflow; detailed numerical and mesh-sensitivity validation remain separate.

## Plate section inputs (0.5.0.0)

Plate geometry follows Rhino document units; Plate.Length is always metres.
Plate Material physical values are SI regardless of Rhino units:

- EA: N/m out of plane.
- EI: N m2/m out of plane (dimensionally N m).
- w: N/m/m, weight per plate length per out-of-plane metre (dimensionally N/m2).
- Poisson ratio: dimensionless.

For a homogeneous rectangular section of thickness t per metre out of plane, the
simple section inputs are EA=E*t, EI=E*t^3/12, and w=gamma*t. Do not enter E in the
EA input or volumetric gamma in w. These conversions do not establish cracked concrete
stiffness, reinforcement effects, strength or an appropriate constitutive assumption.
The isotropic defaults E=30e9 Pa, t=0.4 m, gamma=24000 N/m3 give EA=12e9 N/m,
EI=160e6 N m2/m, w=9600 N/m/m. PLAXIS receives these values in its m/N/s project units.

## Excavation WP2 settings

Plate Interface segments follow Rhino document units and convert to metres. Rinter and
K0 are dimensionless. K0 is currently derived by PLAXIS automatic material determination;
no manual K0 input is exposed. Plate-line refinement shares Refinement passes with region
refinement and occurs before meshd using the SI element-size setting.

## Discrete anchors and struts (0.7.0.0)

Anchor Material.EA is N per individual element. LSpacing is metres out of plane and is
transmitted independently. For an axial element with length L [m], EA/L has units N/m.
Do not enter EA/L into EA and do not divide EA by LSpacing before transfer. PLAXIS handles
the per-metre plane-strain contribution of spaced anchors. Plate EA remains N/m out of
plane; the two material types deliberately have different input units.

Example only: E=210e9 Pa and A=0.01 m2 give EA=2.1e9 N. At L=8 m, EA/L=262.5e6 N/m
per individual element. Spacing=3 m is a separate physical input. Geometry follows Rhino
units; numeric EA and spacing do not. Node-to-Node Anchor.Length always reports metres.

## Structural Output (0.8.0.0)

Plate X/Y/Ux/Uy are metres; Nx2D and Q2D are N/m; M2D is N m/m.
Anchor N in the supported 2025.1 workflow is force per individual anchor [N]. The
additional per-width output divides by spacing [m]. For example, -9000 N at 3 m spacing
is -3000 N/m, not -27000 N. Preserve native local force signs. Tensile plate axial forces
are positive; consult the native force diagrams for Q/M and compare anchor signs in Output.
Do not sum duplicated nodal rows or convert them into an envelope without an explicit rule.
The reader rejects non-metre or non-newton Output projects instead of silently converting.
Preview curves are converted into Rhino units; numerical outputs always remain SI.

References: installed PLAXIS 2D 2025.1 Reference Manual, sections 9.4.5 and 9.4.9;
[2024.1 result-name changes](https://bentleysystems.service-now.com/community?id=kb_article&sysparm_article=KB0107771).

## Point loads and schematic glyphs (0.13.0.0)

Point Load Fx/Fy are N/m out of plane in the plane-strain model (Reference Manual 2025.1,
section 5.3.1). Values are passed unchanged to native Fx/Fy in the configured N/m/s project;
the applied moment M is explicitly zero. Do not enter an unconverted discrete 3D force.
Point coordinates use Rhino document units; Preview size is always metres. Arrow geometry
is converted back to document units. Its length encodes neither load magnitude nor phase
activation. Line Load preserves its existing strip convention and numerical values.
