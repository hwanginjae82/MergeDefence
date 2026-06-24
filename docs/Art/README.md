# 아트 문서 README

이 폴더는 Merge Defence의 아트 제작 파이프라인 기준 문서입니다.
Codex, Claude, 작업자는 새 아트 작업을 시작하기 전에 이 문서를 먼저 읽습니다.

## 프로젝트 기준

- 프로젝트 루트: `A:\MergeDefence`
- Unity 프로젝트도 `A:\MergeDefence` 기준으로 확인합니다.
- 문서, 원본 이미지, 생성 결과, Unity 에셋 경로는 모두 A 드라이브 기준으로 기록합니다.

## 읽는 순서

1. `01-concept-direction.md`
   - 에셋 컨셉을 잡는 기준입니다.

2. `02-2d-generation-for-3d.md`
   - 3D 모델로 뽑기 좋은 2D 기준 이미지를 만드는 규약입니다.

3. `03-comfyui-to-3d-model.md`
   - ComfyUI/Hunyuan3D로 GLB 모델을 생성하는 규약입니다.

4. `04-unity-prefab-import-rules.md`
   - GLB/FBX/텍스처를 Unity 프리팹으로 정리하는 규약입니다.

5. `05-3d-render-checklist.md`
   - Unity에서 실제 3D 결과를 검수하는 체크리스트입니다.

6. `작업기록/`
   - 개별 에셋별 입력, 출력, 실패, 다음 작업을 기록합니다.

## 기본 파이프라인

```text
컨셉 정의
-> 3D화용 2D 기준 이미지 생성
-> ComfyUI/Hunyuan3D로 GLB 생성
-> Blender 또는 Unity 도구로 FBX/텍스처/머티리얼 정리
-> Unity 프리팹 생성
-> 씬 배치 후 렌더 검수
-> 작업기록 업데이트
```

## 문서 작성 규칙

- 추측은 적지 않습니다. 확인한 사실과 다음 작업만 기록합니다.
- 실패 원인은 숨기지 않고 남깁니다.
- 경로는 `A:\MergeDefence` 기준으로 씁니다.
- 특정 에셋 작업은 `작업기록/asset-name.md`에 남깁니다.
- 오래된 내용은 루트에 흩뿌리지 말고 해당 문서에 합칩니다.
