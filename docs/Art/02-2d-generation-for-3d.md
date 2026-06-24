# 02. 2D Generation For 3D

이 문서는 3D 모델 생성에 사용할 2D 기준 이미지를 만드는 규약입니다.
ComfyUI/Hunyuan3D에 넣을 이미지는 완성 일러스트가 아니라, 단일 오브젝트 기준 이미지여야 합니다.

## 핵심 원칙

- 한 이미지에는 오브젝트 하나만 둡니다.
- 전체 12개 시트 이미지를 그대로 넣지 않습니다.
- 오브젝트가 프레임 밖으로 잘리면 안 됩니다.
- 배경은 단순해야 합니다.
- 그림자, 연기, 화염, 빛 이펙트는 약하게 둡니다.
- 모델 앞 방향을 알 수 있게 만듭니다.

## 추천 구도

- 3/4 view를 우선 사용합니다.
- 카메라는 살짝 위에서 내려보는 느낌이 좋습니다.
- 바닥 접지와 주요 형태가 보여야 합니다.
- 대포는 포신 방향이 명확해야 합니다.
- 좌우 대칭이 필요한 에셋은 너무 비틀지 않습니다.

## 이미지 조건

권장:

```text
single object
clear silhouette
simple background
full object visible
soft lighting
limited effects
mobile game toy miniature style
```

비권장:

```text
multiple objects
cropped object
busy background
heavy smoke
strong perspective distortion
thin tiny details
realistic noisy material
```

## 파일명 규칙

2D 기준 이미지는 아래 규칙을 사용합니다.

```text
kingdom_cannon_06_fire_reference.png
kingdom_cannon_07_pirate_reference.png
```

ComfyUI input 복사 위치:

```text
A:\AI\ComfyUI_windows_portable\ComfyUI\input\{asset_name}_reference.png
```

프로젝트 참고 이미지 위치:

```text
A:\MergeDefence\docs\참고이미지\{asset_name}_reference.png
```

## 3D화 전 체크

1. 한 이미지에 오브젝트가 하나만 있는가?
2. 전체 형태가 잘리지 않았는가?
3. 배경이 단순한가?
4. 앞 방향을 추정할 수 있는가?
5. 작은 부품보다 큰 덩어리가 먼저 보이는가?
6. 이펙트가 모델로 굳어질 위험이 적은가?
