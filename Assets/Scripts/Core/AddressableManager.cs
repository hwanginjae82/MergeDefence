using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class AddressableManager : MonoSingleton<AddressableManager>
{
    private readonly Dictionary<string, AsyncOperationHandle> _handles = new();

    public async Task<T> LoadAsync<T>(string key) where T : Object
    {
        if (_handles.TryGetValue(key, out var cached))
            return cached.Result as T;

        var handle = Addressables.LoadAssetAsync<T>(key);
        await handle.Task;

        if (handle.Status != AsyncOperationStatus.Succeeded)
        {
            Debug.LogError($"Addressable 로드 실패: {key}");
            return null;
        }

        _handles[key] = handle;
        return handle.Result;
    }

    public void Release(string key)
    {
        if (!_handles.TryGetValue(key, out var handle)) return;
        Addressables.Release(handle);
        _handles.Remove(key);
    }

    protected override void Awake()
    {
        base.Awake();
    }

    void OnDestroy()
    {
        foreach (var handle in _handles.Values)
            Addressables.Release(handle);
        _handles.Clear();
    }
}
