import re
import sys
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

BASE_ENTITY_FIELDS = {"id", "checksum", "created_at"}
IMAGE_ENTITY_FIELDS = {"alpha_channel", "animated", "game", "height", "image_id", "url", "width"}


def to_pascal_case(name: str) -> str:
    """Convert snake_case to PascalCase."""
    return "".join(word.capitalize() for word in name.split("_"))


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

            fields.append({
                "name": to_pascal_case(field_name),
                "original_name": field_name,
                "type": cs_type,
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

    output_dir.mkdir(parents=True, exist_ok=True)

    proto_content = proto_path.read_text(encoding="utf-8")
    messages, enums = parse_proto(proto_content, image_messages)

    if skip_messages:
        print(f"Skipping messages: {', '.join(sorted(skip_messages))}")
    if image_messages:
        print(f"Image entities: {', '.join(sorted(image_messages))}")

    for enum in enums:
        file_content = generate_enum_file(enum, namespace)
        (output_dir / f"{enum['name']}.cs").write_text(file_content, encoding="utf-8")

    skipped = 0
    for msg in messages:
        if msg["name"] in skip_messages:
            skipped += 1
            continue
        file_content = generate_class_file(msg, namespace)
        (output_dir / f"{msg['name']}.cs").write_text(file_content, encoding="utf-8")

    generated = len(messages) - skipped
    print(f"Done! Generated {generated} classes and {len(enums)} enums -> {output_dir}/")
    if skipped:
        print(f"Skipped {skipped} message(s).")


if __name__ == "__main__":
    main()