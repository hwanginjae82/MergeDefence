# 작업기록: kingdom_cannon_06_fire

## 상태

`kingdom_cannon_06_fire`는 ComfyUI/Hunyuan3D로 textured GLB가 생성되었고, Unity 프로젝트 안에 FBX, texture, material, prefab 후보가 존재합니다.

## 프로젝트 기준

```text
A:\MergeDefence
```

## 입력 이미지

ComfyUI input:

```text
A:\AI\ComfyUI_windows_portable\ComfyUI\input\kingdom_cannon_06_fire_reference.png
```

프로젝트 참고 이미지:

```text
A:\MergeDefence\docs\참고이미지\kingdom_cannon_06_fire_reference.png
```

## ComfyUI 결과

```text
A:\AI\ComfyUI_windows_portable\ComfyUI\output\3D\kingdom_cannon_06_fire_mesh_test_00001_.glb
A:\AI\ComfyUI_windows_portable\ComfyUI\output\3D\kingdom_cannon_06_fire_textured_test_00001_.glb
```

## Unity 결과

```text
Assets/Art/Generated3D/SourceGLB/kingdom_cannon_06_fire.glb
Assets/Art/Generated3D/Models/kingdom_cannon_06_fire.fbx
Assets/Art/Generated3D/Textures/kingdom_cannon_06_fire/Image_0.png
Assets/Art/Generated3D/Materials/kingdom_cannon_06_fire.mat
Assets/Art/Generated3D/Prefabs/kingdom_cannon_06_fire.prefab
```

## GLB 검사 결과

Blender 검사에서 확인한 내용:

```text
Objects: 2
Meshes: 2
Materials: 3
Packed texture: Image_0, 2048x2048
Material_0 uses Image_0
```

## 실패와 주의사항

- 전체 12-cannon sheet를 Hunyuan3D에 넣으면 안 됩니다.
- 반드시 crop된 단일 cannon reference를 사용합니다.
- Codex Unity MCP 호출은 `Connection revoked`로 실패했습니다.
- Unity Editor에서 직접 prefab을 확인해야 합니다.

## 다음 작업

1. Unity에서 아래 prefab을 씬에 배치합니다.

```text
Assets/Art/Generated3D/Prefabs/kingdom_cannon_06_fire.prefab
```

2. `05-3d-render-checklist.md` 기준으로 검수합니다.
3. 방향이 `+Z`인지 확인합니다.
4. scale과 pivot을 게임 기준으로 맞춥니다.
5. 결과를 이 문서에 업데이트합니다.
