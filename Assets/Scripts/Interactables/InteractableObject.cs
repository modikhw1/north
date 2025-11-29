using UnityEngine;

/// <summary>
/// Base class for interactable objects in the world
/// </summary>
public abstract class InteractableObject : MonoBehaviour, IInteractable
{
    [Header("Interaction Settings")]
    [SerializeField] protected string interactionPrompt = "Press E to interact";
    [SerializeField] protected bool isOneTimeUse = false;
    [SerializeField] protected bool requiresItem = false;
    [SerializeField] protected string requiredItemID;

    [Header("Visual Feedback")]
    [SerializeField] protected GameObject highlightEffect;
    [SerializeField] protected Material highlightMaterial;

    protected bool hasBeenUsed = false;
    protected bool isHighlighted = false;
    private Material originalMaterial;
    private Renderer objectRenderer;

    protected virtual void Awake()
    {
        objectRenderer = GetComponent<Renderer>();
        if (objectRenderer != null)
        {
            originalMaterial = objectRenderer.material;
        }
    }

    public virtual bool CanInteract()
    {
        if (isOneTimeUse && hasBeenUsed)
            return false;

        return true;
    }

    public virtual void Interact(GameObject interactor)
    {
        if (!CanInteract()) return;

        if (isOneTimeUse)
        {
            hasBeenUsed = true;
        }

        OnInteract(interactor);
    }

    protected abstract void OnInteract(GameObject interactor);

    public virtual string GetInteractionPrompt()
    {
        return interactionPrompt;
    }

    public virtual void Highlight(bool highlight)
    {
        isHighlighted = highlight;

        if (highlightEffect != null)
        {
            highlightEffect.SetActive(highlight);
        }

        if (highlightMaterial != null && objectRenderer != null)
        {
            objectRenderer.material = highlight ? highlightMaterial : originalMaterial;
        }
    }

    protected virtual void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Highlight(true);
        }
    }

    protected virtual void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Highlight(false);
        }
    }
}

/// <summary>
/// A door that can be opened/closed
/// </summary>
public class Door : InteractableObject
{
    [Header("Door Settings")]
    [SerializeField] private bool isOpen = false;
    [SerializeField] private float openAngle = 90f;
    [SerializeField] private float openSpeed = 2f;
    [SerializeField] private bool useAnimation = false;
    [SerializeField] private Animator doorAnimator;

    [Header("Lock Settings")]
    [SerializeField] private bool isLocked = false;
    [SerializeField] private string keyID;

    private Quaternion closedRotation;
    private Quaternion openRotation;
    private Quaternion targetRotation;

    protected override void Awake()
    {
        base.Awake();

        closedRotation = transform.rotation;
        openRotation = Quaternion.Euler(transform.eulerAngles + Vector3.up * openAngle);
        targetRotation = isOpen ? openRotation : closedRotation;
    }

    void Update()
    {
        if (!useAnimation)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, openSpeed * Time.deltaTime);
        }
    }

    public override bool CanInteract()
    {
        return base.CanInteract() && !isLocked;
    }

    protected override void OnInteract(GameObject interactor)
    {
        ToggleDoor();
    }

    public void ToggleDoor()
    {
        isOpen = !isOpen;
        targetRotation = isOpen ? openRotation : closedRotation;

        if (useAnimation && doorAnimator != null)
        {
            doorAnimator.SetBool("IsOpen", isOpen);
        }
    }

    public void Unlock()
    {
        isLocked = false;
    }

    public void Lock()
    {
        isLocked = true;
    }

    public override string GetInteractionPrompt()
    {
        if (isLocked)
            return "Locked";
        return isOpen ? "Close Door" : "Open Door";
    }
}

/// <summary>
/// A switch/button that triggers events
/// </summary>
public class Switch : InteractableObject
{
    [Header("Switch Settings")]
    [SerializeField] private bool isOn = false;
    [SerializeField] private GameObject[] targetObjects;

    public event System.Action<bool> OnSwitchToggled;

    protected override void OnInteract(GameObject interactor)
    {
        isOn = !isOn;

        foreach (GameObject target in targetObjects)
        {
            if (target != null)
            {
                ITriggerable triggerable = target.GetComponent<ITriggerable>();
                if (triggerable != null)
                {
                    if (isOn)
                        triggerable.OnTrigger(gameObject);
                    else
                        triggerable.OnUntrigger(gameObject);
                }
            }
        }

        OnSwitchToggled?.Invoke(isOn);
    }

    public override string GetInteractionPrompt()
    {
        return isOn ? "Turn Off" : "Turn On";
    }
}

/// <summary>
/// A collectible item
/// </summary>
public class Collectible : InteractableObject
{
    [Header("Collectible Settings")]
    [SerializeField] private string itemID;
    [SerializeField] private int value = 1;
    [SerializeField] private CollectibleType type = CollectibleType.Generic;

    [Header("Effects")]
    [SerializeField] private float rotationSpeed = 50f;
    [SerializeField] private float bobSpeed = 2f;
    [SerializeField] private float bobHeight = 0.25f;
    [SerializeField] private GameObject collectEffect;
    [SerializeField] private AudioClip collectSound;

    private Vector3 startPosition;

    public enum CollectibleType
    {
        Generic,
        Coin,
        Health,
        Ammo,
        Key,
        PowerUp
    }

    protected override void Awake()
    {
        base.Awake();
        startPosition = transform.position;
        isOneTimeUse = true;
    }

    void Update()
    {
        // Rotation
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);

        // Bobbing
        float newY = startPosition.y + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }

    protected override void OnInteract(GameObject interactor)
    {
        Collect(interactor);
    }

    private void Collect(GameObject collector)
    {
        // Spawn effect
        if (collectEffect != null)
        {
            Instantiate(collectEffect, transform.position, Quaternion.identity);
        }

        // Play sound
        if (collectSound != null && AudioManager.Instance != null)
        {
            AudioSource.PlayClipAtPoint(collectSound, transform.position);
        }

        // Apply effect based on type
        switch (type)
        {
            case CollectibleType.Coin:
                ScoreManager.Instance?.AddScore(value);
                break;
            case CollectibleType.Health:
                collector.GetComponent<PlayerHealth>()?.Heal(value);
                break;
                // Add more cases as needed
        }

        Destroy(gameObject);
    }

    public string GetItemID() => itemID;
    public int GetValue() => value;
    public CollectibleType GetCollectibleType() => type;
}
