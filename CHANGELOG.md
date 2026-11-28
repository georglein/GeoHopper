# Changelog

## Example publication

- Include the maintainer-provided retaining-wall Grasshopper definition after password
  and local-path cleanup and an Octopus reset. Document dependencies and first-run setup.
- Verify archive readability and unchanged component/source connections after removing
  a residual saved Folder value. No fresh numerical validation is claimed.

## Unreleased repository maintenance

- Replace the Grasshopper placeholder description with the retaining-wall optimization
  demo and its displacement/material-efficiency objectives. Link the definition and
  example notes; record the remaining setup and validation documentation gaps.

- Remove global .gh and .ghx ignore rules so Grasshopper definitions can be staged
  explicitly. Private models and credentials must still stay outside version control;
  this change does not validate or publish any example.

## 0.14.0.2 - HSsmall material property compatibility

- Remove the legacy UseDefault property rejected by the running PLAXIS version.
  Keep explicit HSsmall parameter assignments and use current native property casing.
- Add regression coverage rejecting the obsolete switch; preserve component ports.

## 0.14.0.1 - Native axisymmetric model type

- Translate the unchanged Grasshopper label Axisymmetric to the native PLAXIS token
  axisymmetry. Correct the protocol test to reject the display label as a native value.
- Preserve existing ports, definitions and plane-strain command behavior.

## 0.14.0.0 - Virtual laboratory WP1

- Add Material - HSsmall with a shared continuum-material output, SI stiffness/pressure,
  dimensionless strain, radians, drained behavior and a matching embedded icon.
- Replace the internal two-model flag with an explicit constitutive family; preserve
  existing Linear Elastic and Mohr-Coulomb component GUIDs, ports and native commands.
- Append Model type to Model (index 9): Plane strain default or Axisymmetric. Include
  model type and all HSsmall fields in definition identity.
- Limit HSsmall and axisymmetric WP1 to geometry/material transfer. Reject unsupported
  staged analysis and axisymmetric loads/structures/contacts before native mutation.
- Reject axisymmetric Material Quantity; Region.Area remains meridional section area.
- Add validation and encrypted build regression tests. Native material-field acceptance
  remains subject to the joint Grasshopper/PLAXIS test; no user model was modified.


## Unreleased documentation maintenance

- Align current version, component count, architecture and validation summaries with
  0.13.1.2. Mark superseded asynchronous Automatic test guides as historical.
- Document the existing GitHub update workflow and distinguish source publication from
  local installation. No code, component contracts or installed binaries changed.

## 0.13.1.2 - Release ownership after acknowledged Output close

- After a verified project has been closed successfully, allow Output to expose a
  different project. Leave that project untouched and discard the old session.
- Retain strict identity checks before closing or reading results. Report which
  identity fields differ; compare GUID strings without case sensitivity.
- Cover post-close file, title and GUID changes in encrypted lifecycle regression tests.

## 0.13.1.1 - Recognize closed Output projects

- Treat the native Output response `404 No active project` on GeneralInfo lookup as
  a closed project, including after an acknowledged close and manual closure.
- Preserve errors for other 404 responses, failed close commands and authentication
  failures. HTTP diagnostics now identify the endpoint and sanitized native reason.
- Keep synchronous Automatic evaluation unchanged; fix the cleanup error that paused
  the pipeline while an optimizer continued requesting variants.
- Add regression coverage using the native idle-server response.

## 0.13.1.0 - Shared Output project lifecycle

- Reuse the verified Output endpoint across Calculate.Open Output and point/plate/anchor
  readers for one calculation. Phase queries remain explicit and independently checked.
- Close the managed Output project through the native environment API before the next
  Build or recalculation; verify release before replacing files or running the solver.
- Refuse cleanup of changed project identities. Do not terminate Output processes or
  close unrelated projects. Detect already closed projects and reopen on the next read.
- Keep the Open Output input name and all component GUIDs/ports; clarify its tooltip.
- Include the bounded, redacted view response in invalid-port diagnostics and append
  lifecycle events to GeoHopper-output.log in the run folder. Retry only readiness checks,
  not repeated view commands after a startup failure.
- Native long-run memory/resource improvement remains to be validated with PLAXIS.
  See docs/OUTPUT-SESSION-TEST.md.


## 0.13.0.0 - Point loads and load previews

- Add Point Load with static global Fx/Fy, a region/plate host, explicit activation checks,
  a unique component GUID and matching embedded icon. Applied moment is zero.
- Reuse Model.Loads and Phase.Active loads for mixed point and line load definitions.
- Add schematic resultant arrows directly to both load components, without numeric labels
  or magnitude scaling. Append an optional display-only Preview size input to Line Load.
- Preserve existing ports, GUIDs, scheduling and Output behavior. Native acceptance pending;
  see docs/POINT-LOAD-PREVIEW-TEST.md.


## 0.12.0.0

- Replace background Automatic with synchronous Build/Calculate/result evaluation.
- Preserve Manual/background execution, existing Mode labels, ports, GUIDs and icons.
- Remove automatic debounce and deferred scheduling; return outputs in the same GH evaluation.
- Isolate native async operations from the caller synchronization context; no UI callbacks
  from the synchronous path. Busy Manual jobs must finish before Automatic is used.
- Reevaluate superseded cached build/solve receipts and retain failure pauses.
- Add context-isolation, completion-order tests and synchronous protocol workflow coverage.
- Native Octopus synchronization and failed-objective handling still require joint acceptance.

## 0.11.0.0

- Append Manual/Automatic Mode to Calculate, Read Results, Plate Results and Anchor Results.
- Reuse one scheduling policy for all actions; no new components or icons.
- Serialize Build, Calculate and all Output readers using atomic port reservations.
- Defer automatic contention; pause the connection after actual failures until explicit recovery.
- Include calculation settings in input identity and suppress stale receipt publication.
- Record user acceptance of WP1 automatic Build; WP2 joint native acceptance remains pending.

## 0.10.0.0

- Append Manual/Automatic Mode to Build Model; preserve existing ports and GUID.
- Debounce automatic input changes for 500 ms and retain only the newest pending model.
- Suppress duplicate starts, stale results and automatic retry loops after failure.
- Guard scheduled callbacks against document removal and component locking.
- Keep Calculate and result readers manual; optimizer synchronization is a later work package.
- Add deterministic trigger-policy tests and a gravity-wall acceptance guide.

## 0.9.0.0

- Append Save mode and Base filename to Build Model, preserving its GUID and port indexes.
- New file retains unique UTC timestamp/random filenames; Replace file saves to a fixed target.
- Validate filenames and modes before contacting PLAXIS; include save settings in result validity.
- Remove automatic pre-build saves and `_before` model backups in both modes.
  The legacy Backup file output stays empty for existing GH definitions.
- Add regression coverage and an interactive save-mode acceptance guide.
  Native overwrite and saved-GH migration checks remain pending.

## 0.8.0.1

- Read listable structural result handles through the native count/sublist API.
- Retain direct JSON and legacy array support, bounded sizes and atomic failure.
- Add list-handle regression cases for plates, anchors and malformed replies.


## 0.8.0.0

- Add Plate Results for native nodal coordinates, Ux/Uy, Nx2D, Q2D and M2D.
- Add Anchor Results using the modern NodeToNodeAnchor.N field (force per anchor).
  Equivalent force per width is derived by dividing by model anchor spacing.
- Add Plate Deformation Preview with explicit scaling and Rhino unit conversion.
- Resolve Output source groups and enumerate their cut elements; validate project,
  phase, units, source identity, coordinates and complete array lengths.
- Preserve duplicate force rows and separate native parts; never silently average them.
- Add three matching icons, English documentation and structural regression coverage.
- WP3 native acceptance was confirmed by the maintainer; WP4 native acceptance is pending.


## 0.7.0.2

- Apply unprestressed phase settings to generated NodeToNodeAnchors, not SourceFeatures.
- Keep individual SourceFeature activation; apply prestress settings once per phase only
  when anchors exist. All anchors in a fresh GeoHopper model are currently unprestressed.
- Correct the protocol fixture to distinguish activation handles from cut elements.
- The maintainer confirmed the replacement command succeeds in native PLAXIS.


## 0.7.0.1

- Fix phased anchor prestress assignment by using the native property-level set command.
- Report the phase and anchor before deactivation and prestress assignment.
- Reject the former invalid setter in protocol tests and cover failure diagnostics.


## 0.7.0.0 - Excavation WP3: axial struts (live acceptance pending)

- Add Anchor Material (EA per element and spacing) and Node-to-Node Anchor with line preview.
- Append Model.Anchors and Phase.Active anchors while preserving existing ports and GUIDs.
- Validate optional endpoint plate references, phase supports, IDs/materials and overlap.
- Create shared AnchorMat sets, assign native anchors and resolve staged activation handles.
- Explicitly disable prestress adjustment; this package is elastic and unprestressed.
- Add two embedded icons, core/transfer tests and a joint strut/deeper-excavation test guide.
- Anchor force extraction, capacity, buckling and prestressed ground anchors are not included.
- WP2 calculation and WP3 native acceptance remain pending; no convergence claim is made.

## 0.6.0.0 - Excavation WP2 (live acceptance pending)

- Add Plate Interface for segmented contacts between a plate and a named soil region.
- Permit matching opposite plate faces; reject stale plate references and invalid phase contacts.
- Append Phase.Initial method with backward-compatible Gravity loading and restricted dry K0.
- Append Mesh Settings.Refine plates; refine native geometric lines before meshing.
- Add an embedded icon, excavation validation/transfer tests and a joint acceptance guide.
- Existing two-region contacts and legacy gravity workflows retain their contracts.
- Native side selection, meshing, K0 command acceptance and excavation convergence require live testing.

## 0.5.0.0 - Excavation WP1: plates (user accepted)

- Add Plate Material and Plate, with isotropic elastic SI properties and line preview.
- Append optional Model.Plates and Phase.Active plates without changing existing GUIDs/ports.
- Create and deduplicate plate materials, assign native plate objects and resolve staged
  plate handles after meshing. Apply complete plate activation snapshots in every phase.
- Reject invalid stiffness, conflicting IDs/materials, overlapping plates and out-of-domain lines.
- Add plate core/transfer regression tests, two icons and an interactive acceptance guide.
- No plate interfaces, excavation-specific changes, anchors or plate result extraction yet.
- Live Grasshopper/PLAXIS transfer and old-document compatibility are pending user acceptance.

## 0.4.0.1 - Component icons

- Embed the supplied transparent 24-pixel icons for all 15 components.
- Resolve icons by component class using graphics/manifest.json at build time.
- Validate icon dimensions/resources during build and asset freshness during publication.
- Presentation only: component GUIDs, ports, categories and analysis behavior are unchanged.

## 0.4.0.0 - Work Package 3: Output results and quantities

- Add Result Point, Read Results, Chord Rotation and Material Quantity components.
- Append Calculated model to Calculate; preserve all existing GUIDs and port positions.
- Resolve Output via the port returned by Input view; verify project path/title, metre
  units and named Output phase rather than reusing Input phase GUIDs.
- Return unsmoothed interpolated Ux/Uy, magnitude and downward-positive settlement at
  strictly interior points of active regions. Failed reads return no partial objectives.
- Compute signed chord orientation change in radians and quantities by material ID.
- Guard reads with current build/solve receipts and the shared port job lock.
- Add numerical and encrypted dual-server tests. Production C# Output access was also
  checked read-only against the user's existing solved wall model.
- No optimizer loop, maximum-field search, rigid-body rotation fit or cost model is included.

## 0.3.0.2 - Staged construction object references

- Resolve soil, interface and load names again after gotostages to obtain SourceFeature
  handles instead of reusing geometry-mode GUIDs for phase activation.
- Report the phase and feature being deactivated in build diagnostics.
- Make the encrypted regression fixture reject geometry handles in staged activation.

## 0.3.0.1 - Current interface material property name

- Replace obsolete InterfaceStrengthMethod with InterfaceStrengthDetermination for
  PLAXIS 2025.1 contact materials; set Manual before Rinter.
- Reject the obsolete name in the encrypted analysis fixture. The revised fixture
  reproduces the failure against 0.3.0.0. Component ports and GUIDs are unchanged.
- Bundled z_legacy_files HTML contains outdated material names; cross-check against
  the vendor's current material-property compatibility table.

## 0.3.0.0 - Work Package 2: dry staged analysis

- Add generic Interface, Line Load, Phase, Mesh Settings and Calculate components.
- Append optional analysis inputs to Model and a transient Built model receipt to Build;
  preserve published GUIDs and original port positions.
- Validate shared contact boundaries, load hosts, activation snapshots, phase parents,
  duplicate features and mesh settings before writing to PLAXIS.
- Create custom contact materials, loads, a mesh and explicit dry gravity/plastic phases.
- Set standard supports explicitly; use full active-ID lists and controlled displacement resets.
- Calculate parent phases before descendants, inspect native phase result codes, stop on
  failure, save results and optionally open the final phase in PLAXIS Output.
- Share the per-port build/solve lock and reject obsolete or mismatched build receipts.
- Add core and encrypted analysis regression tests and an English demo walkthrough.
- Live FE convergence and interactive acceptance remain pending. No result extraction
  or optimizer integration is claimed.

## 0.2.0.3 - Non-porous material unit weight

- Omit gammaSat when creating non-porous linear-elastic materials; the live server
  rejects writes to this read-only property. Preserve gammaUnsat and all mechanical inputs.
- Continue sending distinct unsaturated/saturated weights for drained Mohr-Coulomb soil.
- Add regression checks and model the reported read-only restriction in transfer tests.

## 0.2.0.2 - Environment acknowledgements and actionable diagnostics

- Handle successful empty/non-JSON environment acknowledgements without trying to
  decrypt them, following the installed vendor wrapper's Content-Type handling.
- Keep encrypted JSON parsing and reply-code validation for JSON environment replies
  and all command/data replies. Malformed JSON still stops the build.
- Include the build stage, endpoint and decoding stage in response errors without
  exposing response bodies or credentials.
- Reproduce the plain-text environment failure against 0.2.0.1, then validate the
  correction with empty, plain-text, encrypted and malformed response cases.
- The reported live failure remains subject to verification after plugin reload.

## 0.2.0.1 - Native command feedback fix

- Read command success, diagnostics and returned objects from commands[].feedback,
  matching the installed PLAXIS wrapper. Previously a successful save could be
  reported as rejected because the command envelope was interpreted as feedback.
- Correct the encrypted test server response structure and verify error diagnostics
  and rejection of missing feedback before any project reset.
- Reproduce the failure against the previous binary before testing the correction.

## 0.2.0.0 - Work Package 1: geometry and materials

- Add general linear-elastic and drained Mohr-Coulomb material definitions in SI units.
- Add closed XY polygon regions with automatic material-coloured Rhino previews and area output.
- Validate region topology, shared material identity and non-overlapping model assembly.
- Append transient connection settings to the existing Connection component.
- Add explicit asynchronous Build Model with a project-title guard, pre-build backup,
  fresh project creation, m/N/s configuration, returned-object material assignment and unique run files.
- Preserve existing component/library identities and original connection ports.
- Add core and encrypted transfer tests; document pending live Rhino/PLAXIS acceptance.
- Add an English walkthrough for constructing the gravity-wall example together.
- Meshing, phases, interfaces, calculation and results remain later work packages.

## 0.1.0.0 - GeoHopper development foundation

- Rename the library and component UI to GeoHopper, retaining original component/library GUIDs.
- Translate plugin messages, comments, scripts and documentation into English.
- Add XML documentation for C# types and methods and enforce warning-free compilation.
- Separate candidate builds/tests in artifacts/staging from the loaded release in dist.
- Add checksum-verified dependency restoration, candidate verification and source freshness checks.
- Back up previous releases and reject publishing while Rhino is running.
- Document the SI contract, general component roadmap and interactive example workflow.
- Preserve the direct encrypted read-only PLAXIS connection; no model-writing features added.

## Prototype - confirmed by the user

- Direct C# to PLAXIS Input connection from Grasshopper in Rhino 7.
- Read Project.Title using encrypted HTTP without an external Python process.
- Protocol tests against the installed PLAXIS encryption module.
