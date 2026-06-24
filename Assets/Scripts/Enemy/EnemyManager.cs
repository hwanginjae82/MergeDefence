using UnityEngine;
using System.Collections.Generic;

public class EnemyManager : MonoBehaviour
{
    public static EnemyManager Instance { get; private set; }

    [SerializeField] private float spawnZ = 8f;
    [SerializeField] private float spawnXRange = 2f;

    public float BaseLineZ => GridManager.Instance != null ? GridManager.Instance.GridTopZ : -1f;
    public List<Enemy> ActiveEnemies { get; private set; } = new List<Enemy>();

    void Awake()
    {
        Instance = this;
    }

    public void SpawnEnemy(string monsterId)
    {
        MonsterInfo info = TableManager.Instance.Monster.GetById(monsterId);
        if (info == null)
        {
            Debug.LogError($"몬스터 정보 없음: {monsterId}");
            return;
        }

        GameObject prefab = Resources.Load<GameObject>($"Prefabs/Enemies/{info.PrefabName}");
        if (prefab == null)
        {
            Debug.LogError($"프리팹 없음: Prefabs/Enemies/{info.PrefabName}");
            return;
        }

        float x = Random.Range(-spawnXRange, spawnXRange);
        GameObject go = Instantiate(prefab, new Vector3(x, 0.5f, spawnZ), Quaternion.identity);
        Enemy enemy = go.GetComponent<Enemy>();
        enemy.Init(info.Hp, info.Speed, info.Gold);
        ActiveEnemies.Add(enemy);
    }

    public void OnEnemyDied(Enemy enemy)
    {
        ActiveEnemies.Remove(enemy);
        GameManager.Instance.AddGold(enemy.GoldReward);
        Destroy(enemy.gameObject);
    }

    public void OnEnemyReachedBase(Enemy enemy)
    {
        ActiveEnemies.Remove(enemy);
        Destroy(enemy.gameObject);
        GameManager.Instance.OnEnemyReachedBase();
    }
}
