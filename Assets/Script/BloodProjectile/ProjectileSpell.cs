using UnityEngine;

public class ProjectileSpell : MonoBehaviour
{
    public float speed = 12f;
    public float lifetime = 3f;
    public GameObject bloodImpactEffect;

    private Vector3 moveDirection;

    public void Initialize(Vector3 direction)
    {
        moveDirection = direction.normalized;
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        transform.position += moveDirection * speed * Time.deltaTime;
    }

    void OnTriggerEnter(Collider other)
    {
        EnemyTarget enemy = other.GetComponentInParent<EnemyTarget>();

        if (bloodImpactEffect != null)
        {
            Instantiate(bloodImpactEffect, transform.position, Quaternion.identity);
        }

        if (enemy != null)
        {
            enemy.OnHit();
            Destroy(gameObject);
            return;
        }

        Destroy(gameObject);
    }
}