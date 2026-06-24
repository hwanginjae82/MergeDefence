from openpyxl import Workbook
from openpyxl.styles import Font, PatternFill, Alignment, Border, Side

wb = Workbook()
ws = wb.active
ws.title = "Stage"

ws.cell(1, 1).value = "Stage Table"
ws.cell(1, 1).font = Font(bold=True, name="Arial", size=13)
ws.cell(2, 1).value = "스테이지 정보 — 10스테이지마다 보스(골렘) 등장"
ws.cell(2, 1).font = Font(name="Arial", color="595959")

HEADER_ROW = 6
TYPE_ROW   = 7
DATA_START = 8

headers = ["No", "Stage", "WaveCount", "IsBossStage"]
types   = ["int", "int", "int", "bool"]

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

for i in range(100):
    stage_num   = i + 1
    no          = 1000 + stage_num
    wave_count  = 5 + (i // 10)      # 구간마다 웨이브 1씩 증가
    is_boss     = (stage_num % 10 == 0)
    ws.append([no, stage_num, wave_count, str(is_boss).lower()])

col_widths = [8, 8, 12, 14]
for col, w in enumerate(col_widths, 1):
    ws.column_dimensions[ws.cell(1, col).column_letter].width = w

thin = Side(style="thin")
border = Border(left=thin, right=thin, top=thin, bottom=thin)
for r in ws.iter_rows(min_row=HEADER_ROW, max_row=DATA_START + 99, min_col=1, max_col=4):
    for cell in r:
        cell.border = border
        if cell.row >= DATA_START:
            cell.font = Font(name="Arial")

wb.save("A:/MergeDefence/Table/stage.xlsx")
print("done")
