# 05. 3D Render Checklist

이 문서는 Unity에서 3D 에셋을 실제로 확인할 때 쓰는 체크리스트입니다.

## 확인 대상

프리팹 예시:

```text
Assets/Art/Generated3D/Prefabs/kingdom_cannon_06_fire.prefab
```

## 기본 검수

1. 프리팹이 씬에 배치되는가?
2. GameObject가 보이는가?
3. mesh가 비어 있지 않은가?
4. 텍스처가 적용되어 있는가?
5. 머티리얼이 분홍색 오류 상태가 아닌가?
6. scale이 너무 크거나 작지 않은가?
7. pivot이 바닥 중심 근처에 있는가?
8. 앞 방향이 Unity `+Z`인가?

## 모바일 가독성 검수

1. 작은 화면에서 실루엣이 읽히는가?
2. 주요 파츠가 구분되는가?
3. 색이 너무 탁하거나 복잡하지 않은가?
4. 포신, 몸통, 바퀴가 대포처럼 보이는가?
5. 장식이 역할을 방해하지 않는가?

## 렌더 확인 기준

최소 3개 뷰를 확인합니다.

```text
front
side
isometric/game camera
```

대포는 특히 아래를 확인합니다.

```text
barrel direction
wheel contact
body readability
muzzle position
```

## 통과 기준

검수 통과는 다음 상태입니다.

- 씬에서 정상 표시됩니다.
- 머티리얼과 텍스처가 보입니다.
- 방향과 스케일이 게임 기준에 맞습니다.
- 작은 화면에서도 역할이 읽힙니다.
- 추가 수정이 필요하면 작업기록에 남겼습니다.

## 실패 시 기록

실패하면 `작업기록/{asset_name}.md`에 아래를 남깁니다.

```text
problem
screenshot or capture if available
suspected cause
next action
```
