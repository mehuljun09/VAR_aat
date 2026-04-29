using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Attach to any 3D object in the room that the player can pick up or interact with.
/// Works with both mouse-click (desktop) and XR Ray Interactors (VR).
///
/// SETUP:
///   1. Add a Collider to the object (Box / Sphere / Mesh).
///   2. Attach this script.
///   3. (Optional) Assign an outline material for highlight feedback.
///   4. For VR: also add XR Simple Interactable (from XR Interaction Toolkit).
/// </summary>
[RequireComponent(typeof(Collider))]
public class InteractableObject : MonoBehaviour
{
    [Header("Item Identity")]
    public string itemName        = "Unknown Item";
    public string itemDescription = "An interesting object.";

    [Header("Behaviour")]
    public bool isPickable    = true;   // goes into inventory
    public bool isExaminable  = true;   // shows description popup
    public bool destroyOnPickup = true; // remove from world when collected

    [Header("Visuals")]
    [Tooltip("Material swapped onto the renderer when the cursor hovers")]
    public Material highlightMaterial;

    [Header("Events")]
    public UnityEvent OnPickedUp;
    public UnityEvent OnInteracted;
    public UnityEvent OnExamined;

    // Internal
    private Material originalMaterial;
    private Renderer objectRenderer;
    private bool isHighlighted;

    // ─── Unity lifecycle ──────────────────────────────────────────────────────

    void Awake()
    {
        objectRenderer  = GetComponent<Renderer>();
        if (objectRenderer != null)
            originalMaterial = objectRenderer.material;
    }

    // Desktop fallback: click to interact
    void OnMouseDown()
    {
        if (GameManager.Instance != null && !GameManager.Instance.IsPlaying) return;
        Interact();
    }

    void OnMouseEnter() => SetHighlight(true);
    void OnMouseExit()  => SetHighlight(false);

    // ─── Public API ───────────────────────────────────────────────────────────

    /// <summary>
    /// Called by the player controller (mouse click or VR trigger).
    /// Routes to pickup or examine based on flags.
    /// </summary>
    public void Interact()
    {
        if (isPickable)
        {
            PickUp();
            return;
        }
        if (isExaminable)
        {
            Examine();
            return;
        }
        OnInteracted?.Invoke();
    }

    public void PickUp()
    {
        if (!isPickable) return;

        bool added = InventorySystem.Instance.AddItem(this);
        if (!added)
        {
            UIManager.Instance?.ShowMessage("Inventory full!");
            return;
        }

        Debug.Log($"[Interactable] Picked up: {itemName}");
        OnPickedUp?.Invoke();

        if (destroyOnPickup)
            Destroy(gameObject);
        else
            gameObject.SetActive(false);
    }

    public void Examine()
    {
        UIManager.Instance?.ShowExaminePopup(itemName, itemDescription);
        OnExamined?.Invoke();
    }

    public void SetHighlight(bool on)
    {
        if (objectRenderer == null || highlightMaterial == null) return;
        if (isHighlighted == on) return;
        isHighlighted = on;
        objectRenderer.material = on ? highlightMaterial : originalMaterial;
    }
}
