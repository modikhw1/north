using UnityEngine;

/// <summary>
/// Checkpoint trigger zone
/// </summary>
[RequireComponent(typeof(Collider))]
public class Checkpoint : MonoBehaviour
{
    [Header("Checkpoint Settings")]
    [SerializeField] private int checkpointIndex = 0;
    [SerializeField] private bool isActivated = false;
    [SerializeField] private Transform respawnPoint;

    [Header("Visual Feedback")]
    [SerializeField] private GameObject inactiveVisual;
    [SerializeField] private GameObject activeVisual;
    [SerializeField] private ParticleSystem activationEffect;

    [Header("Audio")]
    [SerializeField] private AudioClip activationSound;

    void Start()
    {
        UpdateVisuals();

        Collider col = GetComponent<Collider>();
        if (col != null)
        {
            col.isTrigger = true;
        }

        Vector3 respawnPos = respawnPoint != null ? respawnPoint.position : transform.position;
        LevelManager.Instance?.RegisterCheckpoint(respawnPos, checkpointIndex);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (isActivated) return;

        ActivateCheckpoint();
    }

    private void ActivateCheckpoint()
    {
        isActivated = true;

        Vector3 respawnPos = respawnPoint != null ? respawnPoint.position : transform.position;
        LevelManager.Instance?.SetCheckpoint(respawnPos, checkpointIndex);

        UpdateVisuals();

        if (activationEffect != null)
        {
            activationEffect.Play();
        }

        if (activationSound != null)
        {
            AudioSource.PlayClipAtPoint(activationSound, transform.position);
        }
    }

    private void UpdateVisuals()
    {
        if (inactiveVisual != null)
            inactiveVisual.SetActive(!isActivated);

        if (activeVisual != null)
            activeVisual.SetActive(isActivated);
    }

    public bool IsActivated() => isActivated;
    public int GetIndex() => checkpointIndex;
}
