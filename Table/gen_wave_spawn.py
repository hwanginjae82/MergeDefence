from openpyxl import Workbook
from openpyxl.styles import Font, PatternFill, Alignment, Border, Side

wb = Workbook()
ws = wb.active
ws.title = "WaveSpawn"

ws.cell(1, 1).value = "WaveSpawn Table"
ws.cell(1, 1).font = Font(bold=True, name="Arial", size=13)
ws.cell(2, 1).value = "웨이브별 몬스터 소환 정보 — Stage+Wave 조합으로 조회"
ws.cell(2, 1).font = Font(name="Arial", color="595959")
ws.cell(3, 1).value = "구간: 1~10(고블린), 11~20(고블린+슬라임), 21~30(고블린+고양이), 31~(전체혼합), 보스스테이지(+골렘)"
ws.cell(3, 1).font = Font(name="Arial", color="595959")

HEADER_ROW = 6
TYPE_ROW   = 7
DATA_START = 8

headers = ["No", "Stage", "Wave", "MonsterId", "Count", "Delay", "Interval"]
types   = ["int", "int", "int", "string", "int", "float", "float"]

white_font  = Font(bold=True, name="Arial", color="FFFFFF")
header_fill = PatternFill("solid", start_color="4F81BD")
type_fill   = PatternFill("solid", start_color="D9E1F2")
type_font   = Font(name="Arial", italic=True, color="595959")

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

def get_monsters(stage):
    """구간별 웨이브당 등장 몬스터 목록 반환"""
    is_boss = (stage % 10 == 0)
    section = (stage - 1) // 10

    if   section == 0: pool = ["goblin"]
    elif section == 1: pool = ["goblin", "slime"]
    elif section == 2: pool = ["goblin", "cat"]
    else:              pool = ["goblin", "slime", "cat", "bear"]

    if is_boss:
        pool = pool + ["golem"]
    return pool

def wave_count(stage):
    return 5 + ((stage - 1) // 10)

rows = []
no = 1001
for stage in range(1, 101):
    wc = wave_count(stage)
    monsters = get_monsters(stage)
    scale = 1 + (stage - 1) * 0.05

    for wave in range(1, wc + 1):
        # 웨이브 후반부로 갈수록 몬스터 종류 추가
        wave_ratio = wave / wc
        active = monsters[:max(1, round(len(monsters) * wave_ratio))]

        for mid in active:
            if mid == "golem":
                count    = 1
                delay    = 3.0
                interval = 0.0
            elif mid == "slime":
                count    = round(8 * scale)
                delay    = round(0.5 + wave * 0.1, 1)
                interval = round(0.3, 1)
            elif mid == "cat":
                count    = round(3 * scale)
                delay    = round(0.5 + wave * 0.1, 1)
                interval = round(0.4, 1)
            elif mid == "bear":
                count    = round(2 * scale)
                delay    = round(1.0 + wave * 0.1, 1)
                interval = round(1.0, 1)
            else:  # goblin
                count    = round(5 * scale)
                delay    = round(0.5 + wave * 0.1, 1)
                interval = round(0.5, 1)

            rows.append([no, stage, wave, mid, count, delay, interval])
            no += 1

for row in rows:
    ws.append(row)

col_widths = [8, 8, 8, 14, 8, 8, 10]
for col, w in enumerate(col_widths, 1):
    ws.column_dimensions[ws.cell(1, col).column_letter].width = w

thin = Side(style="thin")
border = Border(left=thin, right=thin, top=thin, bottom=thin)
for r in ws.iter_rows(min_row=HEADER_ROW, max_row=DATA_START + len(rows) - 1, min_col=1, max_col=7):
    for cell in r:
        cell.border = border
        if cell.row >= DATA_START:
            cell.font = Font(name="Arial")

wb.save("A:/MergeDefence/Table/wave_spawn.xlsx")
print(f"done — 총 {len(rows)}행")
