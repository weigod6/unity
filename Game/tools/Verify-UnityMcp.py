"""Read-only MCP verification; no Play, scene writes, gameplay tests, or builds.
Run with the isolated server Python and an unused --output JSON path.
"""
import argparse
import asyncio
from datetime import datetime, timedelta, timezone
import json
from pathlib import Path
import sys
from mcp import ClientSession
from mcp.client.streamable_http import streamablehttp_client


def payload(result):
    if getattr(result, "structuredContent", None) is not None:
        return result.structuredContent
    items = getattr(result, "content", None)
    if items is None:
        items = getattr(result, "contents", [])
    texts = [x.text for x in items if hasattr(x, "text")]
    if len(texts) == 1:
        try:
            return json.loads(texts[0])
        except json.JSONDecodeError:
            return {"text": texts[0]}
    return {"texts": texts}


async def verify(args, record):
    async with streamablehttp_client(args.url) as (read, write, _):
        async with ClientSession(read, write) as session:
            record["initialize"] = (await session.initialize()).model_dump(mode="json", by_alias=True)
            record["mcpHandshakePassed"] = True
            record["tools"] = (await session.list_tools()).model_dump(mode="json", by_alias=True)
            record["resources"] = (await session.list_resources()).model_dump(mode="json", by_alias=True)
            record["resourceTemplates"] = (await session.list_resource_templates()).model_dump(mode="json", by_alias=True)
            record["instances"] = payload(await session.read_resource("mcpforunity://instances"))
            instances = record["instances"].get("instances", [])
            if args.server_only or not instances:
                record["status"] = "server-only-verified" if args.server_only else "waiting-for-unity-editor"
                return 0 if args.server_only else 2
            candidates = [x for x in instances if x.get("name") == Path(args.project).name]
            if len(candidates) != 1:
                raise RuntimeError("Expected exactly one matching Unity instance; refusing ambiguous routing")
            instance = candidates[0]["id"]
            record["selectedInstance"] = instance
            record["setActiveInstance"] = payload(await session.call_tool("set_active_instance", {"instance": instance}))
            record["projectInfo"] = payload(await session.read_resource("mcpforunity://project/info"))
            info = record["projectInfo"]
            data = info.get("data", {})
            if not info.get("success") or Path(data.get("projectRoot", "")).resolve() != Path(args.project).resolve():
                raise RuntimeError("MCP returned wrong project or unsuccessful project-info response")
            record["editorState"] = payload(await session.read_resource("mcpforunity://editor/state"))
            record["activeScene"] = payload(await session.call_tool("manage_scene", {"action": "get_active"}))
            record["hierarchy"] = payload(await session.call_tool("manage_scene", {"action": "get_hierarchy", "max_depth": 2, "max_nodes": 20}))
            record["consoleErrors"] = payload(await session.call_tool("read_console", {"action": "get", "types": ["error"], "count": "20", "format": "json", "include_stacktrace": True}))
            for key in ("projectInfo", "activeScene", "hierarchy", "consoleErrors"):
                if not record[key].get("success"):
                    raise RuntimeError("Read-only MCP call failed: " + key)
            record["unityReadOnlyVerificationPassed"] = True
            record["status"] = "unity-read-only-verified"
            return 0


def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument("--url", default="http://127.0.0.1:8080/mcp")
    p.add_argument("--project", default=str(Path(__file__).resolve().parents[1]))
    p.add_argument("--output", required=True, type=Path)
    p.add_argument("--server-only", action="store_true")
    args = p.parse_args()
    if args.output.exists():
        p.error("Evidence already exists; choose a new output filename")
    record = {"task": "UNITY-MCP-SETUP", "date": datetime.now(timezone(timedelta(hours=8))).isoformat(),
              "timezone": "Asia/Shanghai", "url": args.url, "project": str(Path(args.project).resolve()),
              "client": "Python MCP SDK; native Codex MCP verified separately",
              "mcpHandshakePassed": False, "unityReadOnlyVerificationPassed": False,
              "playRequested": False, "testsRequested": False, "buildRequested": False}
    try:
        code = asyncio.run(verify(args, record))
    except Exception as exc:
        record["status"] = "failed"
        record["error"] = repr(exc)
        code = 1
    args.output.parent.mkdir(parents=True, exist_ok=True)
    args.output.write_text(json.dumps(record, ensure_ascii=False, indent=2), encoding="utf-8")
    print(json.dumps({k: record[k] for k in ("status", "mcpHandshakePassed", "unityReadOnlyVerificationPassed")}, ensure_ascii=False))
    print("Evidence:", args.output)
    return code


if __name__ == "__main__":
    sys.exit(main())
