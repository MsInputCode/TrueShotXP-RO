#!/usr/bin/env zsh
set -euo pipefail

VERSION=$(python3 scripts/sync_and_verify.py)
STAGE_DIR="dist/stage"
OUT_ZIP="dist/MsInputMods-TrueShotXP-${VERSION}.zip"

dotnet test -c Release
dotnet build src/TrueShotXP/TrueShotXP.csproj -c Release

rm -rf "$STAGE_DIR"
mkdir -p "$STAGE_DIR/plugins"

cp src/TrueShotXP/bin/Release/TrueShotXP.dll "$STAGE_DIR/plugins/"
cp packaging/manifest.json "$STAGE_DIR/"
cp packaging/CHANGELOG.md "$STAGE_DIR/"
cp packaging/icon.png "$STAGE_DIR/"
cp README.md "$STAGE_DIR/"
cp LICENSE "$STAGE_DIR/"

rm -f "$OUT_ZIP" dist/MsInputMods-TrueShotXP-*.zip
(cd "$STAGE_DIR" && zip -r "../MsInputMods-TrueShotXP-${VERSION}.zip" .)

echo ""
echo "Packaged release archive: $OUT_ZIP"
python3 -m zipfile -l "$OUT_ZIP"
