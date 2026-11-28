# Examples

## Retaining wall optimization

[Demo1_RetainingWall.gh](grasshopper/Demo1_RetainingWall.gh) explores a parametric
retaining wall model in Grasshopper connected to PLAXIS 2D through GeoHopper and the
PLAXIS Remote Scripting API. Its two design objectives are reducing wall displacements
and minimizing concrete usage as a measure of material efficiency.

### Requirements and first run

Use the repository's documented development environment: Rhino 7 / Grasshopper,
GeoHopper 0.14.0.2 and PLAXIS 2D 2025.1 with remote scripting support. The definition
also contains Octopus; install it before opening the example. The exact Octopus
version used for the original demonstration has not yet been recorded.

1. Follow the [installation guide](../INSTALL.md) and use metres in Rhino.
2. Start with the GeoHopper action components in Manual mode.
3. Configure the Connection host, Input port and your own scripting password locally.
4. Choose a writable local output folder. Use New file for the first transfer.
5. Prepare a dedicated PLAXIS Input project with title `GeoHopper:<model ID>`, using
   the ID supplied to Model. Do not use an unrelated project.
6. Build, calculate and read results once manually; inspect the model and results
   in PLAXIS before enabling Automatic mode and starting Octopus.

Passwords and output paths must be configured by each user. Do not commit a local
copy after entering credentials. PLAXIS project files and calculation results are
not supplied. This description does not establish numerical validation; a fresh
end-to-end run of the publication copy has not been performed.

## Contributing examples

The plaxis/ folder remains a placeholder; generated models and calculation results
are not distributed. Git does not preserve empty directories, so .gitkeep retains it.
Grasshopper .gh and .ghx files are not ignored globally and can be staged explicitly.
PLAXIS model formats remain ignored by default. Only explicitly reviewed,
credential-free examples should be committed; adding a local file does not publish it.
