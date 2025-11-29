using UnityEngine;

/// <summary>
/// Interface for objects that can take damage
/// </summary>
public interface IDamageable
{
    void TakeDamage(float damage);
    void TakeDamage(float damage, Vector3 hitPoint, Vector3 hitDirection);
}

/// <summary>
/// Interface for objects that can be interacted with
/// </summary>
public interface IInteractable
{
    bool CanInteract();
    void Interact(GameObject interactor);
    string GetInteractionPrompt();
}

/// <summary>
/// Interface for objects that can be picked up
/// </summary>
public interface IPickupable
{
    void OnPickup(GameObject picker);
    void OnDrop();
    bool CanPickup();
}

/// <summary>
/// Interface for saveable game objects
/// </summary>
public interface ISaveable
{
    string GetUniqueID();
    object GetSaveData();
    void LoadSaveData(object data);
}

/// <summary>
/// Interface for objects that can be triggered
/// </summary>
public interface ITriggerable
{
    void OnTrigger(GameObject triggerer);
    void OnUntrigger(GameObject triggerer);
}
