# 03. ComfyUI To 3D Model

이 문서는 ComfyUI/Hunyuan3D로 2D 기준 이미지에서 3D GLB를 생성하는 규약입니다.

## 기준 경로

ComfyUI root:

```text
A:\AI\ComfyUI_windows_portable\ComfyUI
```

Input:

```text
A:\AI\ComfyUI_windows_portable\ComfyUI\input
```

Output:

```text
A:\AI\ComfyUI_windows_portable\ComfyUI\output\3D
```

Unity project:

```text
A:\MergeDefence
```

## 입력 규칙

- 반드시 crop된 단일 오브젝트 이미지를 사용합니다.
- 전체 시트 이미지는 사용하지 않습니다.
- 파일명은 에셋 이름을 포함합니다.

예시:

```text
kingdom_cannon_06_fire_reference.png
```

## 출력 규칙

생성된 GLB는 에셋 이름이 포함되도록 보관합니다.

예시:

```text
kingdom_cannon_06_fire_mesh_test_00001_.glb
kingdom_cannon_06_fire_textured_test_00001_.glb
```

텍스처가 포함된 최종 후보는 `textured` 결과를 우선 확인합니다.

## 실패 기록 규칙

ComfyUI 실패는 숨기지 않고 작업기록에 남깁니다.
반드시 기록할 내용:

```text
input image
workflow or config
error message
output file if any
retry change
result
```

## 알려진 실패

2026-06-20 기준으로 확인된 이슈:

- API 테스트 중 Hunyuan3D Wrapper에서 `omegaconf` 누락이 있었습니다.
- `omegaconf` 설치 후에도 일부 graph가 GPU 진입 전 hang 또는 torch access violation을 냈습니다.
- 518x518 입력에서도 Windows access violation이 재현되었습니다.
- 수동 ComfyUI UI에서 known-good workflow를 우선 사용합니다.

## GLB 검사 기준

생성된 GLB는 Blender로 검사합니다.
최소 확인값:

```text
Objects > 0
Meshes > 0
Materials > 0
Texture image exists
Texture is not 0x0
```

예시 검사 결과:

```text
Objects: 2
Meshes: 2
Materials: 3
Packed texture: Image_0, 2048x2048
```

## 성공 기준

GLB 생성 성공은 다음을 모두 만족해야 합니다.

1. 파일이 존재한다.
2. Blender에서 import된다.
3. mesh가 존재한다.
4. texture가 존재한다.
5. Unity로 가져갈 후보로 볼 수 있다.
