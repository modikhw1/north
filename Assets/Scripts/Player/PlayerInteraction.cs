using UnityEngine;

/// <summary>
/// Handles player interaction with world objects
/// </summary>
public class PlayerInteraction : MonoBehaviour
{
    [Header("Interaction Settings")]
    [SerializeField] private float interactionRange = 3f;
    [SerializeField] private LayerMask interactableLayer;
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private KeyCode interactKey = KeyCode.E;
    
    [Header("Pickup Settings")]
    [SerializeField] private Transform holdPoint;
    [SerializeField] private float throwForce = 10f;
    
    private IInteractable currentInteractable;
    private GameObject heldObject;
    private Rigidbody heldRigidbody;
    
    // Events
    public delegate void InteractionEvent(IInteractable interactable);
    public event InteractionEvent OnInteractableFound;
    public event InteractionEvent OnInteractableLost;
    public event InteractionEvent OnInteraction;
    
    void Update()
    {
        CheckForInteractable();
        HandleInteractionInput();
        HandleHeldObject();
    }
    
    private void CheckForInteractable()
    {
        if (cameraTransform == null) return;
        
        Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);
        RaycastHit hit;
        
        if (Physics.Raycast(ray, out hit, interactionRange, interactableLayer))
        {
            IInteractable interactable = hit.collider.GetComponent<IInteractable>();
            
            if (interactable != null && interactable.CanInteract())
            {
                if (currentInteractable != interactable)
                {
                    if (currentInteractable != null)
                    {
                        OnInteractableLost?.Invoke(currentInteractable);
                    }
                    
                    currentInteractable = interactable;
                    OnInteractableFound?.Invoke(currentInteractable);
                }
            }
            else
            {
                ClearCurrentInteractable();
            }
        }
        else
        {
            ClearCurrentInteractable();
        }
    }
    
    private void ClearCurrentInteractable()
    {
        if (currentInteractable != null)
        {
            OnInteractableLost?.Invoke(currentInteractable);
            currentInteractable = null;
        }
    }
    
    private void HandleInteractionInput()
    {
        if (Input.GetKeyDown(interactKey))
        {
            if (heldObject != null)
            {
                DropObject();
            }
            else if (currentInteractable != null)
            {
                currentInteractable.Interact(gameObject);
                OnInteraction?.Invoke(currentInteractable);
            }
        }
        
        // Throw held object
        if (Input.GetMouseButtonDown(0) && heldObject != null)
        {
            ThrowObject();
        }
    }
    
    private void HandleHeldObject()
    {
        if (heldObject != null && holdPoint != null)
        {
            heldObject.transform.position = holdPoint.position;
            heldObject.transform.rotation = holdPoint.rotation;
        }
    }
    
    public void PickupObject(GameObject obj)
    {
        if (heldObject != null) return;
        
        heldObject = obj;
        heldRigidbody = obj.GetComponent<Rigidbody>();
        
        if (heldRigidbody != null)
        {
            heldRigidbody.isKinematic = true;
        }
        
        // Disable collider while holding
        Collider col = obj.GetComponent<Collider>();
        if (col != null)
        {
            col.enabled = false;
        }
    }
    
    public void DropObject()
    {
        if (heldObject == null) return;
        
        if (heldRigidbody != null)
        {
            heldRigidbody.isKinematic = false;
        }
        
        Collider col = heldObject.GetComponent<Collider>();
        if (col != null)
        {
            col.enabled = true;
        }
        
        heldObject = null;
        heldRigidbody = null;
    }
    
    public void ThrowObject()
    {
        if (heldObject == null) return;
        
        Vector3 throwDirection = cameraTransform != null ? cameraTransform.forward : transform.forward;
        
        if (heldRigidbody != null)
        {
            heldRigidbody.isKinematic = false;
            heldRigidbody.AddForce(throwDirection * throwForce, ForceMode.Impulse);
        }
        
        Collider col = heldObject.GetComponent<Collider>();
        if (col != null)
        {
            col.enabled = true;
        }
        
        heldObject = null;
        heldRigidbody = null;
    }
    
    public IInteractable GetCurrentInteractable() => currentInteractable;
    public bool IsHoldingObject() => heldObject != null;
    public GameObject GetHeldObject() => heldObject;
    
    void OnDrawGizmosSelected()
    {
        if (cameraTransform != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(cameraTransform.position, cameraTransform.position + cameraTransform.forward * interactionRange);
        }
    }
}
