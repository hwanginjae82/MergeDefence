using UnityEngine;

public class GridCell : MonoBehaviour
{
    public int Row { get; private set; }
    public int Col { get; private set; }
    public bool IsOccupied => CurrentUnit != null;
    public Unit CurrentUnit { get; private set; }

    public void Init(int row, int col)
    {
        Row = row;
        Col = col;
    }

    public void PlaceUnit(Unit unit)
    {
        CurrentUnit = unit;
        unit.transform.position = transform.position + new Vector3(0, 0.5f, 0);
        unit.CurrentCell = this;
    }

    public void RemoveUnit()
    {
        CurrentUnit = null;
    }
}
