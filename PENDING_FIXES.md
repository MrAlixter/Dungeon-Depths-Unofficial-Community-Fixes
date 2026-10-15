# Pending community fixes

These changes are local and are not included in the published Community Fixes #2 build.

- Manual saves now write a complete replacement before updating the slot and keep the previous file as a `.bak` backup, matching F5 protection. Failed writes report an error without announcing success or removing the legacy save.
