public class WaveSpawnInfo : ITableInfo
{
    public int No { get; set; }
    public int Stage { get; set; }
    public int Wave { get; set; }
    public string MonsterId { get; set; }
    public int Count { get; set; }
    public float Delay { get; set; }
    public float Interval { get; set; }
}

public class WaveSpawnTable : TableBase<WaveSpawnInfo>
{
    protected override string ResourcePath => "Data/wave_spawn.json";

    public WaveSpawnInfo GetById(string id)
    {
        foreach (var info in _dict.Values)
            if (info.MonsterId == id) return info;
        return null;
    }
}
