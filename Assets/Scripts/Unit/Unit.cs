using UnityEngine;

public class Unit : MonoBehaviour
{
    public string UnitId { get; private set; }
    public int Grade { get; private set; }

    private float _damage;
    private float _attackSpeed;
    private float _range;
    private string _projectilePrefab;

    public GridCell CurrentCell { get; set; }

    private float _attackTimer;
    private Enemy _currentTarget;

    public void Init(UnitInfo info)
    {
        UnitId = info.UnitId;
        Grade = info.Grade;
        _damage = info.Damage;
        _attackSpeed = info.AttackSpeed;
        _range = info.Range;
        _projectilePrefab = info.ProjectilePrefab;
    }

    void Update()
    {
        _attackTimer += Time.deltaTime;
        if (_attackTimer >= 1f / _attackSpeed)
        {
            _attackTimer = 0f;
            TryAttack();
        }
    }

    void TryAttack()
    {
        if (EnemyManager.Instance == null) return;
        if (_currentTarget == null || !IsInRange(_currentTarget))
            _currentTarget = FindNearestEnemy();
        if (_currentTarget == null) return;

        FireProjectile(_currentTarget);
    }

    void FireProjectile(Enemy target)
    {
        GameObject prefab = Resources.Load<GameObject>($"Prefabs/Projectiles/{_projectilePrefab}");
        if (prefab == null)
        {
            Debug.LogError($"투사체 프리팹 없음: {_projectilePrefab}");
            return;
        }
        GameObject go = Instantiate(prefab, transform.position + Vector3.up * 0.3f, Quaternion.identity);
        go.GetComponent<Projectile>().Init(target, _damage);
    }

    Enemy FindNearestEnemy()
    {
        Enemy nearest = null;
        float minDist = float.MaxValue;
        var enemies = new System.Collections.Generic.List<Enemy>(EnemyManager.Instance.ActiveEnemies);
        foreach (Enemy enemy in enemies)
        {
            if (enemy == null) continue;
            float dist = Vector3.Distance(transform.position, enemy.transform.position);
            if (dist <= _range && dist < minDist)
            {
                minDist = dist;
                nearest = enemy;
            }
        }
        return nearest;
    }

    bool IsInRange(Enemy enemy)
    {
        return Vector3.Distance(transform.position, enemy.transform.position) <= _range;
    }
}
