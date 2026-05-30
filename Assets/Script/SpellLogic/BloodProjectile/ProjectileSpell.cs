using UnityEngine;

public class ProjectileSpell : MonoBehaviour
{
    public float speed = 12f;
    public float lifetime = 3f;
    public float ignoreCollisionTime = 0.15f;
    public GameObject bloodImpactEffect;

    [Header("Damage")]
    [Tooltip("Damage dealt to enemies on hit. Passed through SpellHitData to OnSpellHit().")]
    public int damageAmount = 10;

    [Tooltip("Name shown in the hit log. Change to match your attack name.")]
    public string attackName = "Basic Attack";

    private Vector3 _moveDirection;
    private float _spawnTime;

    public void Initialize(Vector3 direction)
    {
        _moveDirection = direction.normalized;
        _spawnTime = Time.time;
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        transform.position += _moveDirection * speed * Time.deltaTime;
    }

    void OnTriggerEnter(Collider other)
    {
        // Ignore collisions briefly after spawning to avoid hitting the hand
        if (Time.time - _spawnTime < ignoreCollisionTime) return;

        if (bloodImpactEffect != null)
            Instantiate(bloodImpactEffect, transform.position, Quaternion.identity);

        // Try new hit system first (OnSpellHit with SpellHitData)
        EnemyTarget enemy = other.GetComponentInParent<EnemyTarget>();
        if (enemy != null)
        {
            SpellHitData hitData = new SpellHitData(
                attackName,
                damageAmount,
                transform.position,
                _moveDirection,
                gameObject
            );

            enemy.OnSpellHit(hitData);
            Destroy(gameObject);
            return;
        }

        Destroy(gameObject);
    }
}