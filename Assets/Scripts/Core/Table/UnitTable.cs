public class UnitInfo : ITableInfo
{
    public int No { get; set; }
    public string UnitId { get; set; }
    public int Grade { get; set; }
    public string Name { get; set; }
    public float Damage { get; set; }
    public float Range { get; set; }
    public float AttackSpeed { get; set; }
    public string MergeResult { get; set; }
    public string PrefabName { get; set; }
    public string ProjectilePrefab { get; set; }
}

public class UnitTable : TableBase<UnitInfo>
{
    protected override string ResourcePath => "Data/unit.json";

    public UnitInfo GetById(string unitId)
    {
        foreach (var info in _dict.Values)
            if (info.UnitId == unitId) return info;
        return null;
    }
}
