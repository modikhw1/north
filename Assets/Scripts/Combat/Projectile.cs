using UnityEngine;

/// <summary>
/// Simple projectile for shooting mechanics
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class Projectile : MonoBehaviour, IPooledObject
{
    [Header("Projectile Settings")]
    [SerializeField] private float speed = 20f;
    [SerializeField] private float damage = 10f;
    [SerializeField] private float lifetime = 5f;
    [SerializeField] private bool useGravity = false;

    [Header("Effects")]
    [SerializeField] private GameObject impactEffect;
    [SerializeField] private AudioClip impactSound;
    [SerializeField] private TrailRenderer trail;

    [Header("Layers")]
    [SerializeField] private LayerMask hitLayers;

    private Rigidbody rb;
    private float spawnTime;
    private bool hasHit = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = useGravity;
    }

    public void OnSpawn()
    {
        hasHit = false;
        spawnTime = Time.time;
        
        if (trail != null)
        {
            trail.Clear();
        }
    }

    public void OnDespawn()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }

    void Start()
    {
        spawnTime = Time.time;
    }

    public void Launch(Vector3 direction)
    {
        rb.linearVelocity = direction.normalized * speed;
    }

    public void Launch(Vector3 direction, float customSpeed)
    {
        rb.linearVelocity = direction.normalized * customSpeed;
    }

    void Update()
    {
        if (Time.time - spawnTime > lifetime)
        {
            DestroyProjectile();
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (hasHit) return;
        
        // Check if hit valid layer
        if (hitLayers != 0 && !GameUtilities.IsInLayerMask(collision.gameObject.layer, hitLayers))
        {
            return;
        }

        hasHit = true;

        // Apply damage
        IDamageable damageable = collision.gameObject.GetComponent<IDamageable>();
        if (damageable != null)
        {
            ContactPoint contact = collision.contacts[0];
            damageable.TakeDamage(damage, contact.point, transform.forward);
        }

        // Spawn impact effect
        if (impactEffect != null)
        {
            ContactPoint contact = collision.contacts[0];
            Instantiate(impactEffect, contact.point, Quaternion.LookRotation(contact.normal));
        }

        // Play impact sound
        if (impactSound != null)
        {
            AudioSource.PlayClipAtPoint(impactSound, transform.position);
        }

        DestroyProjectile();
    }

    private void DestroyProjectile()
    {
        // Try to return to pool first
        PooledObject pooled = GetComponent<PooledObject>();
        if (pooled != null)
        {
            pooled.ReturnToPool();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SetDamage(float newDamage)
    {
        damage = newDamage;
    }

    public void SetSpeed(float newSpeed)
    {
        speed = newSpeed;
    }
}
