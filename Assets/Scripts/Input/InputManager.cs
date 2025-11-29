using UnityEngine;
using System;
using System.Collections.Generic;

/// <summary>
/// Centralized input management with rebindable keys
/// </summary>
public class InputManager : MonoBehaviour
{
    private static InputManager instance;
    public static InputManager Instance => instance;

    [System.Serializable]
    public class InputAction
    {
        public string name;
        public KeyCode primaryKey;
        public KeyCode secondaryKey;

        public InputAction(string name, KeyCode primary, KeyCode secondary = KeyCode.None)
        {
            this.name = name;
            this.primaryKey = primary;
            this.secondaryKey = secondary;
        }
    }

    [Header("Input Actions")]
    [SerializeField] private List<InputAction> inputActions = new List<InputAction>();

    [Header("Mouse Settings")]
    [SerializeField] private float mouseSensitivity = 2f;
    [SerializeField] private bool invertMouseY = false;

    private Dictionary<string, InputAction> actionMap = new Dictionary<string, InputAction>();
    private bool inputEnabled = true;

    // Events
    public event Action<string> OnActionPressed;
    public event Action<string> OnActionReleased;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        InitializeDefaultBindings();
        LoadBindings();
    }

    private void InitializeDefaultBindings()
    {
        // Clear and set defaults
        inputActions.Clear();

        // Movement
        inputActions.Add(new InputAction("MoveForward", KeyCode.W, KeyCode.UpArrow));
        inputActions.Add(new InputAction("MoveBackward", KeyCode.S, KeyCode.DownArrow));
        inputActions.Add(new InputAction("MoveLeft", KeyCode.A, KeyCode.LeftArrow));
        inputActions.Add(new InputAction("MoveRight", KeyCode.D, KeyCode.RightArrow));
        inputActions.Add(new InputAction("Jump", KeyCode.Space));
        inputActions.Add(new InputAction("Crouch", KeyCode.LeftControl, KeyCode.C));
        inputActions.Add(new InputAction("Sprint", KeyCode.LeftShift));

        // Actions
        inputActions.Add(new InputAction("Interact", KeyCode.E));
        inputActions.Add(new InputAction("Attack", KeyCode.Mouse0));
        inputActions.Add(new InputAction("SecondaryAttack", KeyCode.Mouse1));
        inputActions.Add(new InputAction("Reload", KeyCode.R));
        inputActions.Add(new InputAction("Use", KeyCode.F));

        // UI
        inputActions.Add(new InputAction("Pause", KeyCode.Escape));
        inputActions.Add(new InputAction("Inventory", KeyCode.Tab, KeyCode.I));
        inputActions.Add(new InputAction("Map", KeyCode.M));

        // Quick slots
        inputActions.Add(new InputAction("Slot1", KeyCode.Alpha1));
        inputActions.Add(new InputAction("Slot2", KeyCode.Alpha2));
        inputActions.Add(new InputAction("Slot3", KeyCode.Alpha3));
        inputActions.Add(new InputAction("Slot4", KeyCode.Alpha4));

        // Build action map
        BuildActionMap();
    }

    private void BuildActionMap()
    {
        actionMap.Clear();
        foreach (var action in inputActions)
        {
            actionMap[action.name] = action;
        }
    }

    void Update()
    {
        if (!inputEnabled) return;

        foreach (var action in inputActions)
        {
            if (GetActionDown(action.name))
            {
                OnActionPressed?.Invoke(action.name);
            }

            if (GetActionUp(action.name))
            {
                OnActionReleased?.Invoke(action.name);
            }
        }
    }

    // Input Query Methods
    public bool GetAction(string actionName)
    {
        if (!inputEnabled) return false;

        if (actionMap.TryGetValue(actionName, out InputAction action))
        {
            return Input.GetKey(action.primaryKey) ||
                   (action.secondaryKey != KeyCode.None && Input.GetKey(action.secondaryKey));
        }
        return false;
    }

    public bool GetActionDown(string actionName)
    {
        if (!inputEnabled) return false;

        if (actionMap.TryGetValue(actionName, out InputAction action))
        {
            return Input.GetKeyDown(action.primaryKey) ||
                   (action.secondaryKey != KeyCode.None && Input.GetKeyDown(action.secondaryKey));
        }
        return false;
    }

    public bool GetActionUp(string actionName)
    {
        if (!inputEnabled) return false;

        if (actionMap.TryGetValue(actionName, out InputAction action))
        {
            return Input.GetKeyUp(action.primaryKey) ||
                   (action.secondaryKey != KeyCode.None && Input.GetKeyUp(action.secondaryKey));
        }
        return false;
    }

    public Vector2 GetMoveInput()
    {
        if (!inputEnabled) return Vector2.zero;

        float horizontal = 0f;
        float vertical = 0f;

        if (GetAction("MoveForward")) vertical += 1f;
        if (GetAction("MoveBackward")) vertical -= 1f;
        if (GetAction("MoveRight")) horizontal += 1f;
        if (GetAction("MoveLeft")) horizontal -= 1f;

        return new Vector2(horizontal, vertical).normalized;
    }

    public Vector2 GetMouseDelta()
    {
        if (!inputEnabled) return Vector2.zero;

        float x = Input.GetAxis("Mouse X") * mouseSensitivity;
        float y = Input.GetAxis("Mouse Y") * mouseSensitivity * (invertMouseY ? -1f : 1f);

        return new Vector2(x, y);
    }

    public float GetScrollWheel()
    {
        if (!inputEnabled) return 0f;
        return Input.GetAxis("Mouse ScrollWheel");
    }

    // Key Rebinding
    public void RebindAction(string actionName, KeyCode newKey, bool isPrimary = true)
    {
        if (actionMap.TryGetValue(actionName, out InputAction action))
        {
            if (isPrimary)
                action.primaryKey = newKey;
            else
                action.secondaryKey = newKey;

            SaveBindings();
        }
    }

    public KeyCode GetActionKey(string actionName, bool isPrimary = true)
    {
        if (actionMap.TryGetValue(actionName, out InputAction action))
        {
            return isPrimary ? action.primaryKey : action.secondaryKey;
        }
        return KeyCode.None;
    }

    public void ResetToDefaults()
    {
        InitializeDefaultBindings();
        SaveBindings();
    }

    // Settings
    public void SetMouseSensitivity(float sensitivity)
    {
        mouseSensitivity = Mathf.Clamp(sensitivity, 0.1f, 10f);
        PlayerPrefs.SetFloat("MouseSensitivity", mouseSensitivity);
        PlayerPrefs.Save();
    }

    public void SetInvertMouseY(bool invert)
    {
        invertMouseY = invert;
        PlayerPrefs.SetInt("InvertMouseY", invert ? 1 : 0);
        PlayerPrefs.Save();
    }

    public void SetInputEnabled(bool enabled)
    {
        inputEnabled = enabled;
    }

    // Save/Load
    private void SaveBindings()
    {
        foreach (var action in inputActions)
        {
            PlayerPrefs.SetInt($"Input_{action.name}_Primary", (int)action.primaryKey);
            PlayerPrefs.SetInt($"Input_{action.name}_Secondary", (int)action.secondaryKey);
        }
        PlayerPrefs.SetFloat("MouseSensitivity", mouseSensitivity);
        PlayerPrefs.SetInt("InvertMouseY", invertMouseY ? 1 : 0);
        PlayerPrefs.Save();
    }

    private void LoadBindings()
    {
        foreach (var action in inputActions)
        {
            if (PlayerPrefs.HasKey($"Input_{action.name}_Primary"))
            {
                action.primaryKey = (KeyCode)PlayerPrefs.GetInt($"Input_{action.name}_Primary");
            }
            if (PlayerPrefs.HasKey($"Input_{action.name}_Secondary"))
            {
                action.secondaryKey = (KeyCode)PlayerPrefs.GetInt($"Input_{action.name}_Secondary");
            }
        }

        mouseSensitivity = PlayerPrefs.GetFloat("MouseSensitivity", 2f);
        invertMouseY = PlayerPrefs.GetInt("InvertMouseY", 0) == 1;

        BuildActionMap();
    }

    // Getters
    public float GetMouseSensitivity() => mouseSensitivity;
    public bool GetInvertMouseY() => invertMouseY;
    public List<InputAction> GetAllActions() => new List<InputAction>(inputActions);
}
