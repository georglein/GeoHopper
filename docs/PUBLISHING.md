# Preparing a public release

This checkout is the development repository for
[georglein/GeoHopper](https://github.com/georglein/GeoHopper).
GitHub source publication, a downloadable release and local plugin installation are
separate operations. A local commit or publish.ps1 does not upload anything to GitHub.

## Updating the public source

1. Inspect Git status and the branch diff. Include matching English documentation.
2. Run build.ps1 for code changes; documentation-only changes need link/consistency checks.
3. Commit only reviewed source, scripts, icons, tests and documentation. Keep private
   models, credentials, binaries and calculation outputs excluded.
4. Fetch the remote and compare the development branch with origin/main.
5. When authorized, push the development branch and prepare a pull request to main.
6. Review and merge deliberately. GitHub's default README reflects main, not an unmerged
   development branch. A source merge does not install the plugin on the developer PC.

The retaining-wall Grasshopper demo is described in [example notes](../examples/README.md).
Before publishing it, review the definition for credentials and private data and include
the linked file in the same source update. Keep examples/plaxis as a placeholder until
a reviewed example is explicitly approved. Retain MIT attribution and third-party notices.

## Release package

Build and publish locally with Rhino closed. Create a release ZIP from these files only:
GeoHopper.gha, GeoHopper.xml, BouncyCastle.Cryptography.dll, BouncyCastle.LICENSE.md,
LICENSE, THIRD-PARTY-NOTICES.md and INSTALL.md.

Do not include Rhino/Grasshopper/PLAXIS assemblies, local configuration, passwords,
artifacts/backups, GH definitions or PLAXIS model/results files. Publish the first build
as a pre-release, with limitations and live validation status visible. Tag the exact
source commit used to build it; do not move an existing public tag to different code.

Use Issues for reproducible sanitized reports and focused branches/pull requests for
changes. CI can be added later; the current full tests require locally installed Rhino
references and the PLAXIS Python encryption module, which are not redistributed.
