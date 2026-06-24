using System.Collections.Generic;
using System.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;

public abstract class TableBase
{
    public abstract Task LoadAsync();
}

public abstract class TableBase<TInfo> : TableBase where TInfo : class, ITableInfo
{
    protected Dictionary<int, TInfo> _dict = new Dictionary<int, TInfo>();

    protected abstract string ResourcePath { get; }

    public override async Task LoadAsync()
    {
        _dict.Clear();
        TextAsset asset = await AddressableManager.Instance.LoadAsync<TextAsset>(ResourcePath);
        if (asset == null) return;

        var list = JsonConvert.DeserializeObject<List<TInfo>>(asset.text);
        if (list == null) return;

        foreach (var info in list)
            _dict[info.No] = info;

        Debug.Log($"{GetType().Name} 로드: {_dict.Count}개");
    }

    public TInfo Get(int no)
    {
        _dict.TryGetValue(no, out TInfo info);
        return info;
    }

    public IEnumerable<TInfo> GetAll() => _dict.Values;
}
