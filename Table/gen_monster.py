from openpyxl import Workbook
from openpyxl.styles import Font, PatternFill, Alignment, Border, Side

wb = Workbook()
ws = wb.active
ws.title = "Monster"

# 1~5행: 설명 영역
ws.cell(1, 1).value = "Monster Table"
ws.cell(1, 1).font = Font(bold=True, name="Arial", size=13)
ws.cell(2, 1).value = "몬스터 종류: 고블린(1000), 고양이(2000), 곰(3000), 미니슬라임(4000), 골렘(5000)"
ws.cell(2, 1).font = Font(name="Arial", color="595959")

# 6행: 헤더
HEADER_ROW = 6
TYPE_ROW   = 7
DATA_START = 8

headers = ["No", "MonsterId", "Name", "Hp", "Speed", "Gold", "PrefabName"]
types   = ["int", "string", "string", "float", "float", "int", "string"]

white_font   = Font(bold=True, name="Arial", color="FFFFFF")
header_fill  = PatternFill("solid", start_color="4F81BD")
type_fill    = PatternFill("solid", start_color="D9E1F2")
type_font    = Font(name="Arial", italic=True, color="595959")

for col, (h, t) in enumerate(zip(headers, types), 1):
    hc = ws.cell(HEADER_ROW, col)
    hc.value = h
    hc.font = white_font
    hc.fill = header_fill
    hc.alignment = Alignment(horizontal="center")

    tc = ws.cell(TYPE_ROW, col)
    tc.value = t
    tc.font = type_font
    tc.fill = type_fill
    tc.alignment = Alignment(horizontal="center")

monsters = [
    (1000, "goblin",  "고블린",    100,  3.0,  10, "Goblin"),
    (2000, "cat",     "고양이",     60,  5.0,  12, "Cat"),
    (3000, "bear",    "곰",        300,  1.5,  20, "Bear"),
    (4000, "slime",   "미니슬라임",  40,  3.0,   5, "Slime"),
    (5000, "golem",   "골렘",     2000,  1.0, 100, "Golem"),
]

row = DATA_START
for base_no, mid, name, base_hp, base_spd, base_gold, prefab in monsters:
    for i in range(100):
        no    = base_no + i + 1
        scale = 1 + i * 0.03
        hp    = round(base_hp  * scale, 1)
        spd   = round(base_spd * (1 + i * 0.005), 2)
        gold  = round(base_gold * scale, 1)
        ws.append([no, mid, name, hp, spd, gold, prefab])
        row += 1

col_widths = [8, 14, 14, 8, 8, 8, 16]
for col, w in enumerate(col_widths, 1):
    ws.column_dimensions[ws.cell(1, col).column_letter].width = w

thin = Side(style="thin")
border = Border(left=thin, right=thin, top=thin, bottom=thin)
for r in ws.iter_rows(min_row=HEADER_ROW, max_row=row-1, min_col=1, max_col=7):
    for cell in r:
        cell.border = border
        if cell.row >= DATA_START:
            cell.font = Font(name="Arial")

wb.save("A:/MergeDefence/Table/monster.xlsx")
print("done")
