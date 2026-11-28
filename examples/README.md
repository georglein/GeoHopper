# Examples

## Retaining wall optimization

[Demo1_RetainingWall.gh](grasshopper/Demo1_RetainingWall.gh) explores a parametric
retaining wall model in Grasshopper connected to PLAXIS 2D through GeoHopper and the
PLAXIS Remote Scripting API. Its two design objectives are reducing wall displacements
and minimizing concrete usage as a measure of material efficiency.

See the [installation guide](../INSTALL.md) for general GeoHopper setup. Demo-specific
software versions, optimizer requirements and step-by-step instructions are not yet
documented. This description does not establish numerical validation of the example.

## Contributing examples

The plaxis/ folder remains a placeholder; generated models and calculation results
are not distributed. Git does not preserve empty directories, so .gitkeep retains it.
Grasshopper .gh and .ghx files are not ignored globally and can be staged explicitly.
PLAXIS model formats remain ignored by default. Only explicitly reviewed,
credential-free examples should be committed; adding a local file does not publish it.
