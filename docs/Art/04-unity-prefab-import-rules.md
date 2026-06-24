# 04. Unity Prefab Import Rules

이 문서는 생성된 3D 결과를 Unity용 프리팹으로 정리하는 규약입니다.

## 기준 경로

Unity project:

```text
A:\MergeDefence
```

Generated asset root:

```text
Assets/Art/Generated3D
```

권장 구조:

```text
Assets/Art/Generated3D/SourceGLB/{asset_name}.glb
Assets/Art/Generated3D/Models/{asset_name}.fbx
Assets/Art/Generated3D/Textures/{asset_name}/Image_0.png
Assets/Art/Generated3D/Materials/{asset_name}.mat
Assets/Art/Generated3D/Prefabs/{asset_name}.prefab
```

## 변환 규칙

GLB에 packed texture가 있으면 외부 PNG로 추출합니다.
FBX는 Unity 임포트용으로 저장합니다.

사용 가능한 변환 스크립트:

```text
tools\convert_glb_to_fbx_external_textures.py
```

Blender 예시 경로:

```text
C:\Program Files\Blender Foundation\Blender 5.1\blender.exe
```

## 머티리얼 규칙

- 기본 머티리얼 수는 적게 유지합니다.
- 텍스처가 있으면 `Image_0.png`를 base texture로 연결합니다.
- 모바일 기준으로 과한 PBR 표현은 피합니다.
- 색상 영역이 작은 화면에서 구분되어야 합니다.

## 프리팹 규칙

프리팹 이름:

```text
{asset_name}.prefab
```

대포 예시:

```text
kingdom_cannon_06_fire.prefab
```

기본 계층은 가능하면 아래 구조를 목표로 합니다.

```text
Root
Body
Barrel
Wheels
Decoration
```

자동 생성 모델이 처음부터 이 구조가 아니어도 됩니다.
검수 후 필요한 경우에만 정리합니다.

## 방향과 스케일

- Unity 기준 앞 방향은 `+Z`입니다.
- 대포는 포신 방향이 `+Z`가 되도록 합니다.
- 바닥 중심을 pivot 기준으로 맞춥니다.
- 같은 계열 에셋은 비슷한 스케일을 유지합니다.

## FBX 임포트 설정 (필수)

FBX `.meta` 파일에서 아래 두 값을 반드시 확인합니다.

```yaml
materialSearch: 2        # All Assets — 프로젝트 전체에서 텍스처 탐색
searchTexturesGlobally: 1
```

기본값(`materialSearch: 1`)은 FBX 상위 폴더만 탐색해서 텍스처를 못 찾습니다.
새 FBX를 임포트할 때마다 이 설정을 적용하고 Unity에서 재임포트합니다.

## Unity 에디터 도구

기존 도구:

```text
Assets/Art/Generated3D/Editor/Generated3DMaterialFixer.cs
```

메뉴:

```text
Tools > Generated 3D > Fix Fire Cannon Material
```

이 도구는 `kingdom_cannon_06_fire`의 FBX, texture, material, prefab을 정리합니다.

## 완료 기준

1. FBX가 Unity에서 import된다.
2. 텍스처가 머티리얼에 연결된다.
3. 프리팹이 생성된다.
4. 씬에 배치했을 때 보인다.
5. 방향, 스케일, 실루엣이 검수 가능하다.
