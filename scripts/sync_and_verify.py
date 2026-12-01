import json
import re
import struct
from pathlib import Path

plugin_text = Path("src/TrueShotXP/TrueShotXPPlugin.cs").read_text()
m = re.search(r'PluginVersion\s*=\s*"([^"]+)"', plugin_text)
assert m, "Could not parse PluginVersion from TrueShotXPPlugin.cs"
ver = m.group(1)

manifest_path = Path("packaging/manifest.json")
manifest = json.loads(manifest_path.read_text())
manifest["version_number"] = ver
assert len(manifest["description"]) <= 250, "manifest description exceeds 250 chars"
manifest_path.write_text(json.dumps(manifest, indent=2) + "\n")

csproj_path = Path("src/TrueShotXP/TrueShotXP.csproj")
csproj_path.write_text(
    re.sub(r"<Version>[^<]+</Version>", f"<Version>{ver}</Version>", csproj_path.read_text(), count=1)
)

icon_bytes = Path("packaging/icon.png").read_bytes()
assert icon_bytes[:8] == b"\x89PNG\r\n\x1a\n", "packaging/icon.png is not a valid PNG"
w, h = struct.unpack(">II", icon_bytes[16:24])
assert (w, h) == (256, 256), f"packaging/icon.png must be 256x256, got {w}x{h}"

print(ver)
