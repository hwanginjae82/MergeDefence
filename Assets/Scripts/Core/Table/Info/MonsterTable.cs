public class MonsterInfo : ITableInfo
{
    public int No { get; set; }
    public string MonsterId { get; set; }
    public string Name { get; set; }
    public float Hp { get; set; }
    public float Speed { get; set; }
    public int Gold { get; set; }
    public string PrefabName { get; set; }
}

public class MonsterTable : TableBase<MonsterInfo>
{
    protected override string ResourcePath => "Data/monster.json";

    public MonsterInfo GetById(string id)
    {
        foreach (var info in _dict.Values)
            if (info.MonsterId == id) return info;
        return null;
    }
}
