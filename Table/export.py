"""
Usage: python export.py <table_name>
  ex)  python export.py monster

엑셀 구조:
  1~5행  : 설명 영역
  6행    : 헤더
  7행    : 타입 (int / float / string / bool)
  8행~   : 데이터

출력:
  - 항상           : Assets/AddressableAssets/Data/<name>.json
  - 스키마 변경 시  : Table/<name>.schema.json
                     Assets/Scripts/Core/Table/Info/<Name>Table.cs
                     Table/<name>.md
"""

import sys
import json
import os
from pathlib import Path

try:
    import openpyxl
except ImportError:
    print("openpyxl 없음: pip install openpyxl")
    sys.exit(1)

# ── 경로 설정 ──────────────────────────────────────────────────
ROOT       = Path(__file__).parent.parent
TABLE_DIR  = Path(__file__).parent
DATA_DIR   = ROOT / "Assets/AddressableAssets/Data"
CS_DIR     = ROOT / "Assets/Scripts/Core/Table/Info"

HEADER_ROW = 6
TYPE_ROW   = 7
DATA_START = 8

TYPE_MAP = {
    "int":    "int",
    "float":  "float",
    "string": "string",
    "bool":   "bool",
}

CS_TYPE_MAP = {
    "int":    "int",
    "float":  "float",
    "string": "string",
    "bool":   "bool",
}

# ── 엑셀 읽기 ──────────────────────────────────────────────────
def read_xlsx(name):
    path = TABLE_DIR / f"{name}.xlsx"
    if not path.exists():
        print(f"파일 없음: {path}")
        sys.exit(1)

    wb = openpyxl.load_workbook(path, data_only=True)
    ws = wb.active

    headers = [ws.cell(HEADER_ROW, c).value for c in range(1, ws.max_column + 1)]
    headers = [h for h in headers if h]
    col_count = len(headers)

    types = [ws.cell(TYPE_ROW, c).value for c in range(1, col_count + 1)]

    rows = []
    for r in range(DATA_START, ws.max_row + 1):
        vals = [ws.cell(r, c).value for c in range(1, col_count + 1)]
        if all(v is None for v in vals):
            continue
        rows.append(vals)

    return headers, types, rows

# ── 스키마 변경 감지 ────────────────────────────────────────────
def load_existing_schema(name):
    path = TABLE_DIR / f"{name}.schema.json"
    if not path.exists():
        return None
    with open(path, encoding="utf-8") as f:
        return json.load(f)

def schema_changed(headers, types, existing):
    if existing is None:
        return True
    props = existing.get("items", {}).get("properties", {})
    if list(props.keys()) != headers:
        return True
    for h, t in zip(headers, types):
        expected = TYPE_MAP.get(t, "string")
        actual   = props.get(h, {}).get("type", "")
        if expected != actual:
            return True
    return False

# ── 데이터 캐스팅 ───────────────────────────────────────────────
def cast(value, type_str):
    if value is None:
        return None
    t = type_str.lower() if type_str else "string"
    if t == "int":
        return int(value)
    if t == "float":
        return float(value)
    if t == "bool":
        return str(value).lower() == "true"
    return str(value)

# ── 생성 함수들 ────────────────────────────────────────────────
def gen_json(name, headers, types, rows):
    data = []
    for row in rows:
        obj = {h: cast(v, t) for h, v, t in zip(headers, row, types)}
        data.append(obj)
    out = DATA_DIR / f"{name}.json"
    DATA_DIR.mkdir(parents=True, exist_ok=True)
    with open(out, "w", encoding="utf-8") as f:
        json.dump(data, f, ensure_ascii=False, indent=2)
    print(f"[JSON]   {out}")


def gen_schema(name, headers, types):
    properties = {}
    for h, t in zip(headers, types):
        properties[h] = {"type": TYPE_MAP.get(t, "string")}
    schema = {
        "$schema": "http://json-schema.org/draft-07/schema#",
        "type": "array",
        "items": {
            "type": "object",
            "properties": properties,
            "required": headers
        }
    }
    out = TABLE_DIR / f"{name}.schema.json"
    with open(out, "w", encoding="utf-8") as f:
        json.dump(schema, f, ensure_ascii=False, indent=2)
    print(f"[SCHEMA] {out}")


def to_pascal(name):
    return "".join(w.capitalize() for w in name.split("_"))

def gen_cs(name, headers, types):
    class_name  = to_pascal(name)
    info_class  = f"{class_name}Info"
    table_class = f"{class_name}Table"

    props = ""
    for h, t in zip(headers, types):
        cs_t = CS_TYPE_MAP.get(t, "string")
        props += f"    public {cs_t} {h} {{ get; set; }}\n"

    # No 기반 키 컬럼 찾기 (첫 번째 int 필드)
    key_field = headers[0]

    # string 타입 Id 필드 찾아서 GetById 생성
    id_field = next((h for h, t in zip(headers, types) if h.endswith("Id") and t == "string"), None)
    get_by_id = ""
    if id_field:
        get_by_id = f"""
    public {info_class} GetById(string id)
    {{
        foreach (var info in _dict.Values)
            if (info.{id_field} == id) return info;
        return null;
    }}"""

    cs = f"""public class {info_class} : ITableInfo
{{
{props.rstrip()}
}}

public class {table_class} : TableBase<{info_class}>
{{
    protected override string ResourcePath => "Data/{name}.json";
{get_by_id}
}}
"""
    out = CS_DIR / f"{table_class}.cs"
    CS_DIR.mkdir(parents=True, exist_ok=True)
    with open(out, "w", encoding="utf-8") as f:
        f.write(cs)
    print(f"[CS]     {out}")


def gen_md(name, headers, types):
    class_name = to_pascal(name)
    rows_md = ""
    for h, t in zip(headers, types):
        rows_md += f"| `{h}` | {t} | |\n"

    md = f"""# {class_name} Table

## 파일
| 종류 | 경로 |
|------|------|
| 데이터 | `Assets/AddressableAssets/Data/{name}.json` |
| 스키마 | `Table/{name}.schema.json` |
| 코드 | `Assets/Scripts/Core/Table/Info/{class_name}Table.cs` |
| 엑셀 | `Table/{name}.xlsx` |

## 필드 정의
| 필드명 | 타입 | 설명 |
|--------|------|------|
{rows_md.rstrip()}
"""
    out = TABLE_DIR / f"{name}.md"
    with open(out, "w", encoding="utf-8") as f:
        f.write(md)
    print(f"[MD]     {out}")


# ── 메인 ───────────────────────────────────────────────────────
def main():
    if len(sys.argv) < 2:
        print("Usage: python export.py <table_name>")
        sys.exit(1)

    name = sys.argv[1].lower()
    headers, types, rows = read_xlsx(name)
    existing_schema = load_existing_schema(name)
    changed = schema_changed(headers, types, existing_schema)

    print(f"[{name}] 스키마 변경: {'있음 → 전체 생성' if changed else '없음 → JSON만 생성'}")

    gen_json(name, headers, types, rows)

    if changed:
        gen_schema(name, headers, types)
        gen_cs(name, headers, types)
        gen_md(name, headers, types)

    print("완료")

if __name__ == "__main__":
    main()
