# 작업기록: kingdom_cannon_08_goblin

## 상태

`FBX 임포트 완료` — 텍스처 자동 연결 확인. 씬 배치 및 프리팹화는 직접 진행.

## 프로젝트 기준

```text
A:\MergeDefence
```

## 입력 이미지

ComfyUI input (복사 완료):

```text
A:\AI\ComfyUI_windows_portable\ComfyUI\input\kingdom_cannon_08_goblin_reference.png
```

프로젝트 참고 이미지:

```text
A:\MergeDefence\docs\아트\참고이미지\kingdom_cannon_08_goblin_reference.png
```

## 사용 워크플로우

```text
A:\MergeDefence\docs\comfyui_hy3d_success_workflow_api.json
```

API 제출 시 변경할 값:

- node `13` → `"image": "kingdom_cannon_08_goblin_reference.png"`
- node `17` → `"filename_prefix": "3D/kingdom_cannon_08_goblin"`
- node `99` → `"filename_prefix": "3D/kingdom_cannon_08_goblin_textured"`

## 알려진 에러

2026-06-21 확인:

```text
Windows fatal exception: access violation
Loading pipeline components...: 50%
File: safetensors/torch.py → load_file
File: ComfyUI-Hunyuan3DWrapper/nodes.py → loadmodel
```

원인 추정: PyTorch `cu126` 사용 중, `cu130+` 필요하다는 WARNING 있음.
이전 06_fire는 성공했으므로 환경이 완전히 망가진 건 아님.
현재 환경에서 재시도 후 실패 시 PyTorch 업그레이드 검토.

## ComfyUI 실행 확인

2026-06-21: ComfyUI 정상 실행 확인 (`http://127.0.0.1:8188` 응답 OK).
수동 종료 후 다음 세션에서 재시작 필요.

## Unity 결과

```text
Assets/Art/Generated3D/SourceGLB/kingdom_cannon_08_goblin.glb
Assets/Art/Generated3D/Models/kingdom_cannon_08_goblin.fbx
Assets/Art/Generated3D/Textures/kingdom_cannon_08_goblin/Image_0.png
Assets/Art/Generated3D/Materials/kingdom_cannon_08_goblin.mat
```

## FBX 임포트 설정 변경 (2026-06-21)

`materialSearch: 2`, `searchTexturesGlobally: 1` 로 변경.
이후 FBX 임포트 시 텍스처 자동 연결됨. 별도 툴 불필요.

## 다음 작업

1. Unity에서 FBX 씬에 드래그 → 스케일/방향 확인
2. `05-3d-render-checklist.md` 기준 검수
3. 문제 없으면 프리팹으로 저장
