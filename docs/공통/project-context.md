# Project Context

## Project Root

```text
A:\MergeDefence
```

`A:\MergeDefence`가 프로젝트의 기준 루트입니다.
Unity Editor, 문서, 에셋, 작업 기록은 이 경로를 기준으로 확인합니다.

## Project Summary

Merge Defence는 모바일 Unity 기반 merge-defense 게임입니다.
현재는 기획, 아트 파이프라인, 3D 에셋 제작 규약을 정리하면서 초기 제작 기반을 만드는 단계입니다.

## Current Documentation Structure

```text
docs/공통
docs/기획
docs/아트
docs/프로그램
```

## Main Work Areas

### 기획

게임 규칙, 플레이 흐름, 피치 문서를 보관합니다.

```text
docs/기획/game-design-document.md
docs/기획/pitch.html
```

### 아트

컨셉, 2D 기준 이미지, ComfyUI/Hunyuan3D 3D화, Unity 프리팹 변환, 렌더 검수 문서를 보관합니다.

```text
docs/아트/README.md
docs/아트/01-concept-direction.md
docs/아트/02-2d-generation-for-3d.md
docs/아트/03-comfyui-to-3d-model.md
docs/아트/04-unity-prefab-import-rules.md
docs/아트/05-3d-render-checklist.md
docs/아트/작업기록/
```

### 프로그램

개발 작업 규칙과 코드 작업 관련 문서를 보관합니다.

```text
docs/프로그램/codex-working-rules.md
```

## Current Art Pipeline

```text
컨셉 정의
-> 3D화용 2D 기준 이미지 생성
-> ComfyUI/Hunyuan3D로 GLB 생성
-> Unity용 FBX/텍스처/머티리얼/프리팹 정리
-> 렌더 검수
-> 작업기록 업데이트
```

## Current Cannon 3D Work

현재 기록된 3D화 작업:

```text
docs/아트/작업기록/kingdom_cannon_06_fire.md
```

Unity prefab 후보:

```text
Assets/Art/Generated3D/Prefabs/kingdom_cannon_06_fire.prefab
```

## Current Status: 2026-06-20

문서 구조 정리를 완료했습니다.

완료된 정리:

- `docs` 루트는 `공통`, `기획`, `아트`, `프로그램` 네 영역으로 정리되었습니다.
- 깨져 있던 기획 문서는 새 `docs/기획/game-design-document.md`로 교체되었습니다.
- 아트 파이프라인 문서는 `docs/아트` 아래에 새 규약 문서로 재작성되었습니다.
- ComfyUI 로그와 workflow json은 `docs/아트/comfyui-runs`로 이동했습니다.
- 참고 이미지와 3D 입력 이미지는 `docs/아트` 아래로 이동했습니다.
- 에이전트 인수인계 규칙은 `docs/공통/agent-handoff.md`에 정리되었습니다.

현재 다음 우선 작업 후보:

1. `kingdom_cannon_06_fire` 프리팹을 Unity 씬에서 검수합니다.
2. `docs/아트/05-3d-render-checklist.md` 기준으로 방향, 스케일, 텍스처를 확인합니다.
3. 검수 결과를 `docs/아트/작업기록/kingdom_cannon_06_fire.md`에 업데이트합니다.
4. 이후 MVP 전투 프로토타입 범위를 구체화합니다.
