# Virtual laboratory WP1: HSsmall and axisymmetric transfer

Target: 0.14.0.2. This is a material/geometry transfer test, not a triaxial calculation.
Keep GH/Rhino/PLAXIS test files outside the repository. The existing wall demo is unchanged.

## Grasshopper setup

1. After installation, restart Rhino and check GeoHopper version 0.14.0.2. Use metres.
2. Create a closed World XY rectangle with corners (0,0), (0.025,0), (0.025,0.10),
   (0,0.10). X is radius: do not centre the rectangle across negative X.
3. Add Material - HSsmall. Keep its documented synthetic defaults; ID LabSoil.
   G0ref=100000000 Pa, gamma0.7=0.0001, phi=pi/6 radians; all inputs use SI.
4. Connect the rectangle and material to Region, ID Specimen. Expected area: 0.0025 m2.
5. Add a fresh Model, ID VirtualLab, Margin=0. Connect Regions. Connect a Panel with
   Axisymmetric to Model type. Leave Interfaces, Loads, Phases, Mesh, Plates and Anchors
   unconnected. Do not add Calculate or an optimizer in WP1.
6. Use GeoHopper Connection with your local Input server settings. Never share passwords.
7. Prepare a dedicated PLAXIS Input project with Title GeoHopper:VirtualLab. Connect
   Model/Connection to Build Model in Manual mode. Use a private absolute output folder,
   New file and base filename VirtualLab_WP1. Press Build once and wait for Success.

## Native inspection

- Check Project properties: Axisymmetric, metres/newtons/seconds, 15-noded elements.
- Inspect the contour: radius 0.025 m, height 0.10 m, one region with LabSoil assigned.
- Open material properties and verify HS small, Drained and ALL values against the
  input table in COMPONENTS.md. If PLAXIS displays kPa, 100000000 Pa is 100000 kPa.
- Verify advanced values: nuUr=0.2, m=0.5, pRef=100000 Pa, Rf=0.9, OCR=1,
  POP=0, K0nc approximately 0.5 and dilatancy cut-off disabled.
- Change G0ref to 120000000 Pa and gamma0.7 to 0.0002, build again and verify the
  new material values. Return to the reference values after the check.
- This build intentionally has no prepared mesh or loading phases. Default UI supports
  are not an implemented triaxial test; do not infer test readiness from their presence.

## Guards and compatibility

- A negative radial coordinate or margin crossing X=0 must fail in Model before Build.
- Connecting Mesh/Phases to this model must produce a clear WP1 scope error, not silently
  apply the existing plane-strain support scheme.
- Material Quantity must reject axisymmetric input rather than report area times length.
- Reopen a private copy of the existing wall definition. Its old materials and component
  GUIDs/ports remain unchanged. A fresh Model defaults to Plane strain; compare transfer
  and existing results with the prior known-good run. If an old saved Model lacks the
  appended input, replace that component and reconnect its existing wires.

## Acceptance record

Record installed/native versions, inspected values and any native command rejection.
A successful mock build is not proof of native material acceptance. No test should reset
or overwrite an unrelated user project. WP2 will add the actual laboratory boundaries,
confinement and prescribed displacement history.

## Reference

The installed PLAXIS 2D 2025 command reference lists HS small material properties including
E50ref, EOedRef, EURRef, nuUR, PowerM, pRef, G0ref, gamma07, K0NC, RF, OCR and POP.
[Vendor soil-model scripting reference](https://bentleysystems.service-now.com/community?id=kb_article&sysparm_article=KB0109071).

The legacy UseDefault property is not sent: the running PLAXIS version rejects it.
Verify all exposed values after transfer, including nuUR, pRef, RF and K0NC.
Current naming reference: https://bentleysystems.service-now.com/community?id=kb_article_view&sysparm_article=KB0108381
