using System.Threading.Tasks;
using UnityEngine;

public class TableManager : Singleton<TableManager>
{
    public MonsterTable Monster { get; private set; }
    public StageTable Stage { get; private set; }
    public WaveSpawnTable WaveSpawn { get; private set; }
    public UnitTable Unit { get; private set; }

    public async Task InitAsync()
    {
        Monster   = await LoadTableAsync<MonsterTable>();
        Stage     = await LoadTableAsync<StageTable>();
        WaveSpawn = await LoadTableAsync<WaveSpawnTable>();
        Unit      = await LoadTableAsync<UnitTable>();
        Debug.Log("TableManager 초기화 완료");
    }

    private async Task<T> LoadTableAsync<T>() where T : TableBase, new()
    {
        var table = new T();
        await table.LoadAsync();
        return table;
    }
}
