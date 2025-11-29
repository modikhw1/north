using UnityEngine;

/// <summary>
/// Kill zone that damages or instantly kills entities
/// </summary>
[RequireComponent(typeof(Collider))]
public class KillZone : MonoBehaviour
{
    public enum KillZoneType
    {
        InstantKill,
        DamageOverTime,
        FallDamage
    }

    [Header("Kill Zone Settings")]
    [SerializeField] private KillZoneType zoneType = KillZoneType.InstantKill;
    [SerializeField] private float damagePerSecond = 50f;
    [SerializeField] private bool respawnPlayer = true;
    [SerializeField] private float respawnDelay = 1f;

    [Header("Effects")]
    [SerializeField] private ParticleSystem deathEffect;
    [SerializeField] private AudioClip deathSound;

    void Start()
    {
        Collider col = GetComponent<Collider>();
        if (col != null)
        {
            col.isTrigger = true;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (zoneType == KillZoneType.InstantKill || zoneType == KillZoneType.FallDamage)
        {
            HandleKill(other.gameObject);
        }
    }

    void OnTriggerStay(Collider other)
    {
        if (zoneType == KillZoneType.DamageOverTime)
        {
            IDamageable damageable = other.GetComponent<IDamageable>();
            if (damageable != null)
            {
                damageable.TakeDamage(damagePerSecond * Time.deltaTime);
            }
        }
    }

    private void HandleKill(GameObject obj)
    {
        // Play effects
        if (deathEffect != null)
        {
            Instantiate(deathEffect, obj.transform.position, Quaternion.identity);
        }

        if (deathSound != null)
        {
            AudioSource.PlayClipAtPoint(deathSound, obj.transform.position);
        }

        if (obj.CompareTag("Player"))
        {
            PlayerHealth playerHealth = obj.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(99999f); // Instant kill
            }

            if (respawnPlayer)
            {
                StartCoroutine(RespawnPlayer(obj, respawnDelay));
            }
        }
        else
        {
            IDamageable damageable = obj.GetComponent<IDamageable>();
            if (damageable != null)
            {
                damageable.TakeDamage(99999f);
            }
            else
            {
                Destroy(obj);
            }
        }
    }

    private System.Collections.IEnumerator RespawnPlayer(GameObject player, float delay)
    {
        yield return new WaitForSeconds(delay);

        if (LevelManager.Instance != null && LevelManager.Instance.HasCheckpoint())
        {
            Vector3 respawnPos = LevelManager.Instance.GetSpawnPosition();
            player.transform.position = respawnPos;

            PlayerHealth health = player.GetComponent<PlayerHealth>();
            health?.Revive(1f);
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = new Color(1, 0, 0, 0.3f);

        Collider col = GetComponent<Collider>();
        if (col != null)
        {
            if (col is BoxCollider box)
            {
                Gizmos.matrix = transform.localToWorldMatrix;
                Gizmos.DrawCube(box.center, box.size);
            }
            else if (col is SphereCollider sphere)
            {
                Gizmos.DrawSphere(transform.position + sphere.center, sphere.radius);
            }
        }
    }
}
