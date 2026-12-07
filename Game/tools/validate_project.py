"""Structural checks only; this does not compile or run Unity."""
from pathlib import Path
import json
import re
import sys

root = Path(__file__).resolve().parent.parent
failures = []
def check(ok, message):
    print(('PASS ' if ok else 'FAIL ') + message)
    if not ok:
        failures.append(message)

required = [
    'Assets/GiantMoment/Scenes/M0.unity',
    'Assets/GiantMoment/Runtime/DemoBootstrap.cs',
    'Assets/GiantMoment/Core/CombatRules.cs',
    'Assets/GiantMoment/Editor/ProjectSetup.cs',
    'Packages/manifest.json', 'ProjectSettings/ProjectVersion.txt',
    'README.zh-CN.md',
]
for relative in required:
    check((root / relative).is_file(), 'required ' + relative)
manifest = json.loads((root / 'Packages/manifest.json').read_text(encoding='utf-8-sig'))
check(manifest['dependencies'].get('com.unity.xr.interaction.toolkit') == '3.6.1', 'XRI baseline pinned')
check(manifest['dependencies'].get('com.unity.render-pipelines.universal') == '17.6.0', 'URP baseline pinned')
check(all(not re.search(r'latest|\*|\^|~', version) for version in manifest['dependencies'].values()), 'no floating direct dependencies')
assemblies = {}
for path in (root / 'Assets').rglob('*.asmdef'):
    data = json.loads(path.read_text(encoding='utf-8-sig'))
    assemblies[data['name']] = data
check(len(assemblies) == 5, 'five isolated assemblies')
check(assemblies['GiantMoment.Core'].get('noEngineReferences') is True, 'core does not reference Unity engine')
check(assemblies['GiantMoment.Editor']['includePlatforms'] == ['Editor'], 'editor assembly excluded from players')
guids = {}
for path in (root / 'Assets').rglob('*.meta'):
    match = re.search(r'^guid: ([0-9a-f]{32})$', path.read_text(encoding='utf-8-sig'), re.M)
    check(match is not None, 'valid GUID ' + str(path.relative_to(root)))
    if match:
        guid = match.group(1)
        check(guid not in guids, 'unique GUID ' + guid)
        guids[guid] = path
scene = (root / 'Assets/GiantMoment/Scenes/M0.unity').read_text(encoding='utf-8-sig')
script_meta = (root / 'Assets/GiantMoment/Runtime/DemoBootstrap.cs.meta').read_text(encoding='utf-8-sig')
script_guid = re.search(r'^guid: (.+)$', script_meta, re.M).group(1)
check('guid: ' + script_guid in scene, 'scene bootstrap script reference resolves')
scene_guid = re.search(r'^guid: (.+)$', (root / 'Assets/GiantMoment/Scenes/M0.unity.meta').read_text(), re.M).group(1)
check(scene_guid in (root / 'ProjectSettings/EditorBuildSettings.asset').read_text(), 'build scene GUID resolves')
for path in (root / 'Assets').rglob('*'):
    if path.is_file() and path.suffix != '.meta':
        check(Path(str(path) + '.meta').is_file(), 'meta exists ' + str(path.relative_to(root)))
for path in [p for folder in ('Assets', 'Packages', 'ProjectSettings', 'tools') for p in (root / folder).rglob('*')]:
    if path.is_file() and path.suffix in {'.cs', '.md', '.json', '.asmdef', '.unity', '.asset', '.ps1', '.py', '.txt', '.meta'}:
        data = path.read_text(encoding='utf-8-sig')
        check(chr(0) not in data, 'no null bytes ' + str(path.relative_to(root)))
        if path.suffix == '.json':
            try:
                json.loads(data)
            except json.JSONDecodeError as error:
                check(False, str(path.relative_to(root)) + ': ' + str(error))
check('XRUsages' in (root / 'Assets/GiantMoment/Runtime/HeroInput.cs').read_text(), 'XR usage namespace explicitly aliased')
print('STRUCTURAL FAILURES:', len(failures))
print('Structural checks only; see VALIDATION.json for execution results.')
sys.exit(1 if failures else 0)
