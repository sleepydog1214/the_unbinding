#!/usr/bin/env bash
# Install the pinned Godot 4.8 .NET editor (and optional export templates).
set -euo pipefail

GODOT_VERSION="${GODOT_VERSION:-4.8-stable}"
INSTALL_TEMPLATES="${INSTALL_TEMPLATES:-0}"
DEST="${GODOT_INSTALL_DIR:-$HOME/godot}"
BASE_URL="https://github.com/godotengine/godot/releases/download/${GODOT_VERSION}"
ZIP_NAME="Godot_v${GODOT_VERSION}_mono_linux_x86_64.zip"
TEMPLATES_NAME="Godot_v${GODOT_VERSION}_mono_export_templates.tpz"

mkdir -p "$DEST" /tmp/godot-download
cd /tmp/godot-download

echo "Downloading ${ZIP_NAME}"
curl -fL --retry 4 --retry-delay 4 -o godot.zip "${BASE_URL}/${ZIP_NAME}"
unzip -q -o godot.zip -d "$DEST"

EDITOR="$(find "$DEST" -type f -name 'Godot_v*_mono_linux.x86_64' | head -n 1)"
if [[ -z "$EDITOR" ]]; then
  echo "Godot .NET editor binary was not found after extract." >&2
  exit 1
fi
chmod +x "$EDITOR"
ln -sfn "$EDITOR" "$DEST/godot"

if [[ "$INSTALL_TEMPLATES" == "1" ]]; then
  echo "Downloading ${TEMPLATES_NAME}"
  curl -fL --retry 4 --retry-delay 4 -o templates.tpz "${BASE_URL}/${TEMPLATES_NAME}"
  TEMPLATE_DIR="$HOME/.local/share/godot/export_templates/4.8.stable.mono"
  mkdir -p "$TEMPLATE_DIR"
  unzip -q -o templates.tpz -d /tmp/godot-download/templates
  # The archive contains a templates/ folder.
  if [[ -d /tmp/godot-download/templates/templates ]]; then
    cp -a /tmp/godot-download/templates/templates/. "$TEMPLATE_DIR/"
  else
    cp -a /tmp/godot-download/templates/. "$TEMPLATE_DIR/"
  fi
  echo "Installed export templates to $TEMPLATE_DIR"
fi

"$DEST/godot" --version
echo "GODOT_BIN=$DEST/godot"
