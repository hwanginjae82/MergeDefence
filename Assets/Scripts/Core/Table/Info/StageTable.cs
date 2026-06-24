public class StageInfo : ITableInfo
{
    public int No { get; set; }
    public int Stage { get; set; }
    public int WaveCount { get; set; }
    public bool IsBossStage { get; set; }
}

public class StageTable : TableBase<StageInfo>
{
    protected override string ResourcePath => "Data/stage.json";

}
