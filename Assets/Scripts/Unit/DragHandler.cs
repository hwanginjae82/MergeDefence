using UnityEngine;
using UnityEngine.InputSystem;

public class DragHandler : MonoBehaviour
{
    private Camera mainCam;
    private Unit draggedUnit;
    private GridCell originCell;
    private float dragHeight = 1.5f;

    void Start()
    {
        mainCam = Camera.main;
    }

    void Update()
    {
        var mouse = Mouse.current;
        if (mouse == null) return;

        if (mouse.leftButton.wasPressedThisFrame) OnPress();
        if (mouse.leftButton.isPressed && draggedUnit != null) OnDrag();
        if (mouse.leftButton.wasReleasedThisFrame && draggedUnit != null) OnRelease();
    }

    void OnPress()
    {
        Ray ray = mainCam.ScreenPointToRay(Mouse.current.position.ReadValue());
        if (!Physics.Raycast(ray, out RaycastHit hit)) return;

        Unit unit = hit.collider.GetComponent<Unit>();
        if (unit == null) return;

        draggedUnit = unit;
        originCell = unit.CurrentCell;
        originCell.RemoveUnit();
    }

    void OnDrag()
    {
        Vector3 worldPos = GetMouseWorldPos();
        if (worldPos != Vector3.zero)
            draggedUnit.transform.position = new Vector3(worldPos.x, dragHeight, worldPos.z);
    }

    void OnRelease()
    {
        Vector3 worldPos = GetMouseWorldPos();
        GridCell targetCell = GridManager.Instance.GetNearestCell(worldPos);

        if (targetCell == null)
        {
            originCell.PlaceUnit(draggedUnit);
        }
        else if (!targetCell.IsOccupied)
        {
            targetCell.PlaceUnit(draggedUnit);
        }
        else if (targetCell.CurrentUnit.UnitId == draggedUnit.UnitId)
        {
            MergeUnits(draggedUnit, targetCell);
        }
        else
        {
            originCell.PlaceUnit(draggedUnit);
        }

        draggedUnit = null;
        originCell = null;
    }

    Vector3 GetMouseWorldPos()
    {
        Ray ray = mainCam.ScreenPointToRay(Mouse.current.position.ReadValue());
        Plane plane = new Plane(Vector3.up, Vector3.zero);
        if (plane.Raycast(ray, out float dist))
            return ray.GetPoint(dist);
        return Vector3.zero;
    }

    void MergeUnits(Unit incoming, GridCell targetCell)
    {
        Unit existing = targetCell.CurrentUnit;
        UnitInfo info = TableManager.Instance.Unit.GetById(existing.UnitId);

        targetCell.RemoveUnit();
        Destroy(existing.gameObject);
        Destroy(incoming.gameObject);

        if (string.IsNullOrEmpty(info.MergeResult))
        {
            Debug.Log("최고 등급 유닛입니다.");
            return;
        }

        UnitSpawner.Instance.SpawnUnit(info.MergeResult, targetCell);
    }
}
