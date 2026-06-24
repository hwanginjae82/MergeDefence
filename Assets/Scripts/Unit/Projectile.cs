using UnityEngine;

public class Projectile : MonoBehaviour
{
    private Enemy _target;
    private float _damage;
    private float _speed = 10f;

    public void Init(Enemy target, float damage, float speed = 10f)
    {
        _target = target;
        _damage = damage;
        _speed = speed;
    }

    void Update()
    {
        if (_target == null)
        {
            Destroy(gameObject);
            return;
        }

        Vector3 dir = (_target.transform.position - transform.position).normalized;
        transform.position += dir * _speed * Time.deltaTime;
        transform.forward = dir;

        if (Vector3.Distance(transform.position, _target.transform.position) < 0.2f)
        {
            _target.TakeDamage(_damage);
            Destroy(gameObject);
        }
    }
}
