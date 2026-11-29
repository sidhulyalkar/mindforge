#!/usr/bin/env bash
set -euo pipefail

# Local Unity qualification for the standalone Lucky Seven project.
# Requirements: Unity 2022.3.62f3, a valid Editor license and (optionally)
# the WebGL Build Support module. No green status may be inferred from source.
ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
UNITY_EDITOR="${UNITY_EDITOR:-/Applications/Unity/Hub/Editor/2022.3.62f3/Unity.app/Contents/MacOS/Unity}"
REPORT_DIR="$ROOT/Build/Reports"

if [[ ! -x "$UNITY_EDITOR" ]]; then
  printf 'Unity editor not found: %s\nSet UNITY_EDITOR to the binary path.\n' "$UNITY_EDITOR" >&2
  exit 2
fi

mkdir -p "$REPORT_DIR"
echo "Creating scene and running Unity import/compile..."
"$UNITY_EDITOR" -batchmode -nographics -quit \
  -projectPath "$ROOT" \
  -executeMethod LuckySeven.Editor.LuckySceneBuilder.BuildScene \
  -logFile "$REPORT_DIR/generate.log"

for platform in editmode playmode; do
  echo "Running $platform tests..."
  "$UNITY_EDITOR" -batchmode -quit \
    -projectPath "$ROOT" \
    -runTests -testPlatform "$platform" \
    -testResults "$REPORT_DIR/$platform.xml" \
    -logFile "$REPORT_DIR/$platform.log"

  python3 - "$REPORT_DIR/$platform.xml" <<'PY'
import pathlib, sys, xml.etree.ElementTree as ET
p = pathlib.Path(sys.argv[1])
if not p.exists():
    raise SystemExit(f"NO TEST REPORT: {p}")
root = ET.parse(p).getroot()
failed = int(root.attrib.get("failed", 0))
total = int(root.attrib.get("total", 0))
status = root.attrib.get("result", "")
print(f"{p.name}: {total} tests, {failed} failed, result={status}")
if total == 0 or failed or status.lower() != "passed":
    raise SystemExit(f"Unity test gate failed: {p}")
PY
done

if [[ "${BUILD_WEBGL:-0}" == "1" ]]; then
  echo "Building WebGL..."
  "$UNITY_EDITOR" -batchmode -nographics -quit \
    -projectPath "$ROOT" \
    -executeMethod LuckySeven.Editor.LuckySceneBuilder.BuildWebGL \
    -logFile "$REPORT_DIR/webgl.log"
  [[ -f "$ROOT/Build/WebGL/index.html" ]] || {
    echo "WebGL build produced no index.html" >&2
    exit 1
  }
fi

echo "Local qualification completed. Reports: $REPORT_DIR"
