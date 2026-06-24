using UnityEngine;

public class Enemy : MonoBehaviour
{
    private float _maxHp;
    private float _moveSpeed;
    private bool _isDead;

    public float CurrentHp { get; private set; }
    public int GoldReward { get; private set; }
    public float HpRatio => Mathf.Clamp01(CurrentHp / _maxHp);

    public void Init(float hp, float speed, int gold)
    {
        _maxHp = hp;
        CurrentHp = hp;
        _moveSpeed = speed;
        GoldReward = gold;
        GameUI.Instance?.RegisterEnemy(this);
    }

    void Update()
    {
        if (_isDead) return;
        transform.Translate(Vector3.back * _moveSpeed * Time.deltaTime);

        if (transform.position.z < EnemyManager.Instance.BaseLineZ)
            EnemyManager.Instance.OnEnemyReachedBase(this);
    }

    public void TakeDamage(float damage)
    {
        if (_isDead) return;
        CurrentHp -= damage;
        GameUI.Instance?.UpdateHpBar(this, CurrentHp, _maxHp);
        if (CurrentHp <= 0)
        {
            _isDead = true;
            EnemyManager.Instance.OnEnemyDied(this);
        }
    }

    void OnDestroy()
    {
        GameUI.Instance?.UnregisterEnemy(this);
    }
}
