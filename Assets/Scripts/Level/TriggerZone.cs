using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Generic trigger zone for level events
/// </summary>
[RequireComponent(typeof(Collider))]
public class TriggerZone : MonoBehaviour
{
    public enum TriggerType
    {
        OnEnter,
        OnExit,
        OnStay,
        OnEnterAndExit
    }

    [Header("Trigger Settings")]
    [SerializeField] private TriggerType triggerType = TriggerType.OnEnter;
    [SerializeField] private string[] validTags = { "Player" };
    [SerializeField] private bool oneShot = true;
    [SerializeField] private float cooldown = 0f;

    [Header("Events")]
    [SerializeField] private UnityEvent onTriggerActivated;
    [SerializeField] private UnityEvent onTriggerDeactivated;
    [SerializeField] private UnityEvent<GameObject> onTriggerActivatedWithObject;

    [Header("Debug")]
    [SerializeField] private bool showDebug = true;
    [SerializeField] private Color gizmoColor = new Color(0, 1, 0, 0.3f);

    private bool hasTriggered = false;
    private float lastTriggerTime = -999f;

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
        if (triggerType != TriggerType.OnEnter && triggerType != TriggerType.OnEnterAndExit)
            return;

        if (!IsValidTarget(other.gameObject))
            return;

        if (!CanTrigger())
            return;

        Activate(other.gameObject);
    }

    void OnTriggerExit(Collider other)
    {
        if (triggerType != TriggerType.OnExit && triggerType != TriggerType.OnEnterAndExit)
            return;

        if (!IsValidTarget(other.gameObject))
            return;

        if (triggerType == TriggerType.OnEnterAndExit)
        {
            Deactivate(other.gameObject);
        }
        else if (CanTrigger())
        {
            Activate(other.gameObject);
        }
    }

    void OnTriggerStay(Collider other)
    {
        if (triggerType != TriggerType.OnStay)
            return;

        if (!IsValidTarget(other.gameObject))
            return;

        if (!CanTrigger())
            return;

        Activate(other.gameObject);
    }

    private bool IsValidTarget(GameObject obj)
    {
        foreach (string tag in validTags)
        {
            if (obj.CompareTag(tag))
                return true;
        }
        return false;
    }

    private bool CanTrigger()
    {
        if (oneShot && hasTriggered)
            return false;

        if (cooldown > 0 && Time.time - lastTriggerTime < cooldown)
            return false;

        return true;
    }

    private void Activate(GameObject triggerer)
    {
        hasTriggered = true;
        lastTriggerTime = Time.time;

        onTriggerActivated?.Invoke();
        onTriggerActivatedWithObject?.Invoke(triggerer);

        if (showDebug)
        {
            Debug.Log($"Trigger '{gameObject.name}' activated by {triggerer.name}");
        }
    }

    private void Deactivate(GameObject triggerer)
    {
        onTriggerDeactivated?.Invoke();

        if (showDebug)
        {
            Debug.Log($"Trigger '{gameObject.name}' deactivated by {triggerer.name}");
        }
    }

    public void ResetTrigger()
    {
        hasTriggered = false;
    }

    void OnDrawGizmos()
    {
        Gizmos.color = gizmoColor;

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
