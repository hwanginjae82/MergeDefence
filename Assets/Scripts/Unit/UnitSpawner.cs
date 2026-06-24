using UnityEngine;

public class UnitSpawner : MonoBehaviour
{
    public static UnitSpawner Instance { get; private set; }

    void Awake()
    {
        Instance = this;
    }

    public void SpawnUnit(string unitId, GridCell cell)
    {
        UnitInfo info = TableManager.Instance.Unit.GetById(unitId);
        if (info == null)
        {
            Debug.LogError($"유닛 정보 없음: {unitId}");
            return;
        }

        GameObject prefab = Resources.Load<GameObject>($"Prefabs/Units/{info.PrefabName}");
        if (prefab == null)
        {
            Debug.LogError($"프리팹 없음: Prefabs/Units/{info.PrefabName}");
            return;
        }

        GameObject go = Instantiate(prefab);
        Unit unit = go.GetComponent<Unit>();
        unit.Init(info);
        cell.PlaceUnit(unit);
    }
}
