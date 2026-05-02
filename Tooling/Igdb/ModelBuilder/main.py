import re
import sys
import shutil
from pathlib import Path

# --- Type mappings from proto -> C# ---
TYPE_MAP = {
    "uint64": "ulong",
    "uint32": "uint",
    "int64": "long",
    "int32": "int",
    "double": "double",
    "float": "float",
    "bool": "bool",
    "string": "string",
    "bytes": "byte[]",
    "google.protobuf.Timestamp": "DateTimeOffset",
}

# --- Type mappings from proto -> TypeScript ---
TS_TYPE_MAP = {
    "uint64": "number",
    "uint32": "number",
    "int64": "number",
    "int32": "number",
    "double": "number",
    "float": "number",
    "bool": "boolean",
    "string": "string",
    "bytes": "string",
    "google.protobuf.Timestamp": "string",  # ISO 8601 string
}

BASE_ENTITY_FIELDS = {"id", "checksum", "created_at"}
IMAGE_ENTITY_FIELDS = {"alpha_channel", "animated", "game", "height", "image_id", "url", "width"}


def to_pascal_case(name: str) -> str:
    """Convert snake_case to PascalCase."""
    return "".join(word.capitalize() for word in name.split("_"))


def to_camel_case(name: str) -> str:
    """Convert snake_case to camelCase."""
    pascal = to_pascal_case(name)
    return pascal[0].lower() + pascal[1:] if pascal else pascal


def to_endpoint_name(class_name: str) -> str:
    """Convert PascalCase class name to snake_case plural endpoint name."""
    snake = re.sub(r'(?<=[a-z0-9])(?=[A-Z])', '_', class_name).lower()
    if snake.endswith('y') and not snake.endswith('ey') and not snake.endswith('ay') and not snake.endswith('oy'):
        snake = snake[:-1] + 'ies'
    elif snake.endswith(('s', 'sh', 'ch', 'x', 'z')):
        snake += 'es'
    else:
        snake += 's'
    return snake


def map_type(proto_type: str) -> str:
    return TYPE_MAP.get(proto_type, proto_type)


def map_ts_type(proto_type: str) -> str:
    return TS_TYPE_MAP.get(proto_type, proto_type)


def is_result_message(name: str) -> bool:
    return name.endswith("Result")


def is_deprecated(line: str) -> bool:
    return "[deprecated = true]" in line or "[deprecated=true]" in line


def parse_proto(proto_content: str, image_messages: set):
    messages = []
    enums = []

    # Remove single-line comments
    proto_content = re.sub(r'//.*', '', proto_content)

    # --- Parse messages ---
    for match in re.finditer(r'message\s+(\w+)\s*\{([^}]*)\}', proto_content, re.DOTALL):
        name = match.group(1)
        body = match.group(2)

        if is_result_message(name):
            continue

        is_image = name in image_messages

        fields = []
        for line in body.splitlines():
            line = line.strip()
            if not line or is_deprecated(line):
                continue

            line_clean = re.sub(r'\[.*?\]', '', line).strip().rstrip(';').strip()
            field_match = re.match(r'(repeated\s+)?(\S+)\s+(\w+)\s*=\s*\d+', line_clean)
            if not field_match:
                continue

            is_repeated = bool(field_match.group(1))
            proto_type = field_match.group(2)
            field_name = field_match.group(3)

            # Skip fields inherited from base classes
            if field_name in BASE_ENTITY_FIELDS:
                continue
            if is_image and field_name in IMAGE_ENTITY_FIELDS:
                continue

            cs_type = map_type(proto_type)
            if is_repeated:
                cs_type = f"List<{cs_type}>"

            ts_type = map_ts_type(proto_type)
            if is_repeated:
                ts_type = f"{ts_type}[]"

            fields.append({
                "name": to_pascal_case(field_name),
                "camel_name": to_camel_case(field_name),
                "original_name": field_name,
                "type": cs_type,
                "ts_type": ts_type,
            })

        messages.append({"name": name, "fields": fields, "is_image": is_image})

    # --- Parse enums ---
    for match in re.finditer(r'enum\s+(\w+)\s*\{([^}]*)\}', proto_content, re.DOTALL):
        name = match.group(1)
        body = match.group(2)

        values = []
        for line in body.splitlines():
            line = line.strip()
            if not line or is_deprecated(line):
                continue

            line_clean = re.sub(r'\[.*?\]', '', line).strip().rstrip(';').strip()
            value_match = re.match(r'(\w+)\s*=\s*(\d+)', line_clean)
            if not value_match:
                continue

            values.append({
                "name": value_match.group(1),
                "value": int(value_match.group(2)),
            })

        if values:
            enums.append({"name": name, "values": values})

    return messages, enums


# --- C# generators ---

def generate_enum_file(enum: dict, namespace: str) -> str:
    lines = [
        "// Auto-generated from IGDB proto file. Do not edit manually.",
        "",
        f"namespace {namespace};",
        "",
        f"public enum {enum['name']}",
        "{",
    ]
    for v in enum["values"]:
        lines.append(f"    {v['name']} = {v['value']},")
    lines += ["}"]
    return "\n".join(lines)


def generate_class_file(msg: dict, namespace: str) -> str:
    needs_list = any(f["type"].startswith("List<") for f in msg["fields"])
    needs_date_converter = any(f["type"] == "DateTimeOffset" for f in msg["fields"])
    is_image = msg.get("is_image", False)

    base_class = "BaseIgdbImageEntity" if is_image else "BaseIgdbEntity"
    endpoint = to_endpoint_name(msg["name"])

    lines = [
        "// Auto-generated from IGDB proto file. Do not edit manually.",
        "using System.Text.Json.Serialization;",
        "using IGDB.Attributes;",
    ]

    if needs_list:
        lines.append("using System.Collections.Generic;")

    if needs_date_converter:
        lines.append("using Common.JsonConverters;")

    lines += [
        "",
        f"namespace {namespace};",
        "",
        f"[IgdbEndpoint(\"{endpoint}\")]",
        f"public sealed class {msg['name']} : {base_class}",
        "{",
    ]

    for i, f in enumerate(msg["fields"]):
        if i > 0:
            lines.append("")
        cs_type = f'{f["type"]}?'
        lines.append(f'    [JsonPropertyName("{f["original_name"]}")]')
        if f["type"] == "DateTimeOffset":
            lines.append(f"    [JsonConverter(typeof(UnixTimestampConverter))]")
        lines.append(f"    public {cs_type} {f['name']} {{ get; set; }}")

    lines += ["}"]
    return "\n".join(lines)


# --- TypeScript generators ---

def generate_ts_enum_file(enum: dict) -> str:
    lines = [
        "// Auto-generated from IGDB proto file. Do not edit manually.",
        "",
        f"export enum {enum['name']} {{",
    ]
    for v in enum["values"]:
        lines.append(f"    {v['name']} = {v['value']},")
    lines += ["}"]
    return "\n".join(lines)


def generate_ts_interface_file(msg: dict, enums: list, all_message_names: set) -> str:
    enum_names = {e["name"] for e in enums}
    known_types = enum_names | all_message_names
    is_image = msg.get("is_image", False)

    imports = []
    for f in msg["fields"]:
        # Strip array suffix to get the raw type
        raw_ts_type = f["ts_type"].replace("[]", "")
        if raw_ts_type in known_types and raw_ts_type != msg["name"]:
            imports.append(raw_ts_type)

    base_interface = "BaseIgdbImageEntity" if is_image else "BaseIgdbEntity"

    lines = ["// Auto-generated from IGDB proto file. Do not edit manually."]
    lines.append(f'import type {{ {base_interface} }} from "./base";')

    for imp in sorted(set(imports)):
        lines.append(f'import type {{ {imp} }} from "./{imp}";')

    lines += [
        "",
        f"export interface {msg['name']} extends {base_interface} {{",
    ]

    for f in msg["fields"]:
        lines.append(f"    {f['camel_name']}?: {f['ts_type']} | null;")

    lines += ["}"]
    return "\n".join(lines)


def generate_ts_base_file() -> str:
    return "\n".join([
        "// Auto-generated from IGDB proto file. Do not edit manually.",
        "",
        "export interface BaseIgdbEntity {",
        "    id?: number | null;",
        "    checksum?: string | null;",
        "    createdAt?: string | null;",
        "}",
        "",
        "export interface BaseIgdbImageEntity extends BaseIgdbEntity {",
        "    alphaChannel?: boolean | null;",
        "    animated?: boolean | null;",
        "    game?: number | null;",
        "    height?: number | null;",
        "    imageId?: string | null;",
        "    url?: string | null;",
        "    width?: number | null;",
        "}",
    ])


def generate_ts_index_file(messages: list, enums: list, skip_messages: set) -> str:
    lines = ["// Auto-generated from IGDB proto file. Do not edit manually.", ""]
    lines.append('export * from "./base";')
    for enum in enums:
        lines.append(f'export * from "./{enum["name"]}";')
    for msg in messages:
        if msg["name"] not in skip_messages:
            lines.append(f'export * from "./{msg["name"]}";')
    return "\n".join(lines)


def main():
    if len(sys.argv) < 2:
        print("Usage: python proto_to_csharp.py <path_to_proto_file> [namespace] [output_dir] [--skip=Foo,Bar] [--image=Foo,Bar]")
        print("Example: python proto_to_csharp.py igdbapi.proto IGDB.Models ./Generated --skip=AgeRating --image=Screenshot,Artwork")
        sys.exit(1)

    proto_path = Path(sys.argv[1])

    positional = [a for a in sys.argv[2:] if not a.startswith("--")]
    namespace = positional[0] if len(positional) > 0 else "IGDB.Models"
    output_dir = Path(positional[1]) if len(positional) > 1 else proto_path.parent / "Generated"

    skip_messages = set()
    image_messages = set()
    for arg in sys.argv[1:]:
        if arg.startswith("--skip="):
            skip_messages = set(arg[len("--skip="):].split(","))
        if arg.startswith("--image="):
            image_messages = set(arg[len("--image="):].split(","))

    if not proto_path.exists():
        print(f"Error: file not found: {proto_path}")
        sys.exit(1)

    if output_dir.exists():
        shutil.rmtree(output_dir)

    csharp_dir = output_dir / "csharp"
    typescript_dir = output_dir / "typescript"
    csharp_dir.mkdir(parents=True, exist_ok=True)
    typescript_dir.mkdir(parents=True, exist_ok=True)

    proto_content = proto_path.read_text(encoding="utf-8")
    messages, enums = parse_proto(proto_content, image_messages)

    if skip_messages:
        print(f"Skipping messages: {', '.join(sorted(skip_messages))}")
    if image_messages:
        print(f"Image entities: {', '.join(sorted(image_messages))}")

    # --- Generate C# ---
    for enum in enums:
        file_content = generate_enum_file(enum, namespace)
        (csharp_dir / f"{enum['name']}.cs").write_text(file_content, encoding="utf-8")

    cs_skipped = 0
    for msg in messages:
        if msg["name"] in skip_messages:
            cs_skipped += 1
            continue
        file_content = generate_class_file(msg, namespace)
        (csharp_dir / f"{msg['name']}.cs").write_text(file_content, encoding="utf-8")

    # --- Generate TypeScript ---
    (typescript_dir / "base.ts").write_text(generate_ts_base_file(), encoding="utf-8")

    for enum in enums:
        file_content = generate_ts_enum_file(enum)
        (typescript_dir / f"{enum['name']}.ts").write_text(file_content, encoding="utf-8")

    ts_skipped = 0
    all_message_names = {m["name"] for m in messages}
    for msg in messages:
        if msg["name"] in skip_messages:
            ts_skipped += 1
            continue
        file_content = generate_ts_interface_file(msg, enums, all_message_names)
        (typescript_dir / f"{msg['name']}.ts").write_text(file_content, encoding="utf-8")

    (typescript_dir / "index.ts").write_text(
        generate_ts_index_file(messages, enums, skip_messages),
        encoding="utf-8"
    )

    cs_generated = len(messages) - cs_skipped
    ts_generated = len(messages) - ts_skipped
    print(f"Done!")
    print(f"  C#:         {cs_generated} classes, {len(enums)} enums -> {csharp_dir}/")
    print(f"  TypeScript: {ts_generated} interfaces, {len(enums)} enums + index.ts -> {typescript_dir}/")
    if cs_skipped:
        print(f"  Skipped {cs_skipped} message(s).")


if __name__ == "__main__":
    main()