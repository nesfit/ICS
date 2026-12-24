#!/usr/bin/env bash
# Records the GIFs in assets/gif from the tapes with https://github.com/charmbracelet/vhs
#   nix shell nixpkgs#vhs nixpkgs#chromium -c bash record.sh
cd "$(dirname "$0")" || exit 1
for tape in *.tape; do VHS_NO_SANDBOX=true vhs "$tape" & done
wait
