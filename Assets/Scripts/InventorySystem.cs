using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Singleton inventory.  Tracks items the player has collected.
/// Attach to an empty GameObject called "InventorySystem".
///
/// SETUP: Drag UIManager to the onInventoryChanged event in the Inspector
///        so the HUD refreshes whenever items are added/removed.
/// </summary>
public class InventorySystem : MonoBehaviour
{
    public static InventorySystem Instance { get; private set; }

    [Header("Capacity")]
    public int maxSlots = 8;

    [Header("Events")]
    public UnityEvent OnInventoryChanged;   // UI listens here

    // Backing store
    private List<InteractableObject> items = new List<InteractableObject>();

    public IReadOnlyList<InteractableObject> Items => items.AsReadOnly();
    public int Count => items.Count;

    // ─── Unity lifecycle ──────────────────────────────────────────────────────

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    // ─── Public API ───────────────────────────────────────────────────────────

    /// <returns>true if item was successfully added.</returns>
    public bool AddItem(InteractableObject item)
    {
        if (item == null) return false;
        if (items.Count >= maxSlots)
        {
            Debug.Log("[Inventory] Full — cannot add " + item.itemName);
            return false;
        }

        items.Add(item);
        Debug.Log($"[Inventory] Added: {item.itemName}  ({items.Count}/{maxSlots})");
        OnInventoryChanged?.Invoke();
        return true;
    }

    /// <summary>Remove item by name (e.g. when used on a puzzle).</summary>
    public bool RemoveItem(string itemName)
    {
        InteractableObject found = items.Find(i => i.itemName == itemName);
        if (found == null) return false;

        items.Remove(found);
        Debug.Log($"[Inventory] Used/removed: {itemName}");
        OnInventoryChanged?.Invoke();
        return true;
    }

    /// <summary>Check if the player is carrying a specific item.</summary>
    public bool HasItem(string itemName)
    {
        return items.Exists(i => i.itemName == itemName);
    }

    /// <summary>Clear everything (e.g. on game reset).</summary>
    public void Clear()
    {
        items.Clear();
        OnInventoryChanged?.Invoke();
    }
}
