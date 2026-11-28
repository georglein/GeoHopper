# GeoHopper

<p align="center">
  <img src="docs/images/GeoHopper.png" alt="GeoHopper logo" width="420">
</p>

**Parametric geotechnical modelling in Grasshopper, analysed with PLAXIS 2D.**

GeoHopper is an early-stage C# plugin for Rhino 7 / Grasshopper. Define geometry,
materials, contacts, loads and construction phases in Grasshopper, run a PLAXIS
analysis, and read displacements, structural forces and material quantities back into your
parametric workflow. The connection uses the local encrypted scripting API directly:
no Python backend or JSON exchange files are needed at runtime.

Current development version: **0.14.0.2**, with 25 components. Long-run native resource
acceptance remains open. This is a prototype, not a validated design tool.
Rhino and PLAXIS are separate proprietary products and are not included.
GeoHopper is an independent project, not an official Seequent, Bentley or McNeel product.

## Components

| Component | Purpose |
|---|---|
| GeoHopper Connection | Check the Input server and provide connection settings |
| Material - Linear Elastic | Define a non-porous elastic continuum material |
| Material - Mohr-Coulomb | Define drained soil properties |
| Material - HSsmall | Define drained small-strain soil parameters (geometry/material transfer in WP1) |
| Plate Material | Define isotropic elastic plate section stiffness and weight |
| Plate | Define a straight structural plate with material-coloured preview |
| Anchor Material | Define elastic axial rigidity per element and out-of-plane spacing |
| Node-to-Node Anchor | Define a straight axial connection with optional plate attachment checks |
| Region | Assign a material to a closed XY polygon and preview it |
| Model | Assemble and validate the model definition |
| Interface | Define contact between two continuum regions |
| Plate Interface | Define a segmented plate/soil contact with phase validation |
| Line Load | Apply a uniform boundary load with schematic arrows |
| Point Load | Apply a concentrated force to a region or plate with a schematic arrow |
| Phase | Specify construction stages and complete activation states |
| Mesh Settings | Set element size and local refinement |
| Build Model | Transfer, mesh, prepare phases and save a managed model |
| Calculate | Calculate phases and verify success |
| Result Point | Define an interior sampling location |
| Read Results | Return point displacements and settlement |
| Chord Rotation | Measure orientation change between two sampled points |
| Material Quantity | Calculate section area and extruded material volume |
| Plate Results | Read plate nodal displacement, axial/shear force and bending moment |
| Anchor Results | Read force per discrete anchor and equivalent force per width |
| Plate Deformation Preview | Display original and exaggerated deformed plate lines |

See the [component catalogue](docs/COMPONENTS.md) for ports and units.

## Compatibility and installation

Tested development environment: Windows, Rhino 7 / Grasshopper and PLAXIS 2D 2025.1.
Other Rhino/PLAXIS versions are not yet verified. PLAXIS must support remote scripting;
users need their own software installations and appropriate licenses.

- Users: follow [INSTALL.md](INSTALL.md) when a packaged release is available.
- Developers: follow [docs/DEVELOPMENT.md](docs/DEVELOPMENT.md) to build from source.
- No public release download is advertised until a release has actually been published.

## Workflow

Geometry + materials -> Model -> Build Model -> Calculate -> Read Results

Build, Calculate and result readers support Manual (button/background) and Automatic
(changed inputs, synchronous) modes, with shared per-connection exclusion. Automatic
returns results in the current GH evaluation; Rhino can be unresponsive during that work. Build requires a dedicated
PLAXIS project with title `GeoHopper:<model ID>`. It rebuilds the managed model from the current definition.
Choose **New file** for a unique run path or **Replace file** for a fixed target.
Neither mode creates a pre-build backup. Do not use an unrelated production model.
Rhino geometry is converted from document units; physical inputs and outputs use SI.
See [units and signs](docs/UNITS.md) and the [save-mode test guide](docs/SAVE-MODES-TEST.md).

## Scope and limitations

Model supports Plane strain and Axisymmetric. In virtual-laboratory WP1, Axisymmetric
and HSsmall support geometry/material transfer only; phases and meshing are rejected.
The existing analysis supports dry, small-deformation plane-strain continuum models,
standard supports, gravity initialization and plastic construction phases.
There are no groundwater/consolidation controls, SSR safety-phase workflow, built-in optimizer loop or arbitrary support
components. Sampled displacement and chord rotation are not whole-model maxima.
Material volume is a quantity, not a cost estimate.

Automated tests check data validation and protocol behavior; they do not certify the
physical model or FE solution. Verify geometry, contacts, phase activation, convergence
and mesh/domain sensitivity before interpreting engineering results.
See [validation scope](tests/VALIDATION.md), [architecture](docs/ARCHITECTURE.md) and
the [virtual laboratory WP1 test](docs/VIRTUAL-LAB-WP1-TEST.md).

## Examples

**Retaining wall optimization:** Explore a parametric retaining wall model connecting
Grasshopper to PLAXIS 2D through GeoHopper. The demo investigates reducing wall
displacements and minimizing concrete usage as a measure of material efficiency.

See the [Grasshopper definition](examples/grasshopper/Demo1_RetainingWall.gh) and
[example notes](examples/README.md).

## Development and contributions

The plugin source, graphics, documentation and tests are in this repository.
[CONTRIBUTING.md](CONTRIBUTING.md) explains how to report bugs and contribute changes.
See [CHANGELOG.md](CHANGELOG.md) for version history and [AGENTS.md](AGENTS.md) for
coding-agent rules. Existing component IDs and port order must remain compatible.

## License

GeoHopper source, documentation and project graphics are licensed under the
[MIT License](LICENSE). Third-party components retain their own licenses; see
[THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).
