using UnityEngine;

/// <summary>
/// Puzzle 1 — Hidden Key.
/// The player must find a hidden key object in the room and bring it to this lock.
///
/// SETUP:
///  1. Place a 3D key object somewhere hidden in the room.
///  2. Add InteractableObject to it; set itemName = "RoomKey", isPickable = true.
///  3. Place a "Keyhole" object (e.g. a cube near the door).
///  4. Attach THIS script to the Keyhole object.
///  5. Add a Collider (Is Trigger = true) to the Keyhole.
///  6. Set requiredKeyName = "RoomKey" in the Inspector.
/// </summary>
public class Puzzle_HiddenKey : MonoBehaviour
{
    [Header("Config")]
    [Tooltip("Must match the itemName on the key's InteractableObject script")]
    public string requiredKeyName = "RoomKey";
    public string puzzleId        = "HiddenKey";

    [Header("Visuals")]
    [Tooltip("Optional glow or particle on the keyhole when waiting")]
    public GameObject waitingEffect;
    [Tooltip("Optional particle when solved")]
    public GameObject solvedEffect;

    private bool isSolved = false;

    void Start()
    {
        if (waitingEffect != null) waitingEffect.SetActive(true);
    }

    // ─── Works for desktop (OnMouseDown) ────────────────────────────────────

    void OnMouseDown() => TryUnlock();

    // ─── Works for VR trigger / physics trigger ──────────────────────────────

    void OnTriggerEnter(Collider other)
    {
        // If a physical key object is dragged into the trigger zone
        if (other.CompareTag("Key")) TryUnlock();
    }

    // ─── Core logic ──────────────────────────────────────────────────────────

    public void TryUnlock()
    {
        if (isSolved) return;
        if (GameManager.Instance != null && !GameManager.Instance.IsPlaying) return;

        if (!InventorySystem.Instance.HasItem(requiredKeyName))
        {
            UIManager.Instance?.ShowMessage("You need a key for this lock...");
            return;
        }

        // Consume the key from inventory
        InventorySystem.Instance.RemoveItem(requiredKeyName);

        Solve();
    }

    private void Solve()
    {
        isSolved = true;

        if (waitingEffect != null) waitingEffect.SetActive(false);
        if (solvedEffect   != null) solvedEffect.SetActive(true);

        // Animate the keyhole (simple rotation)
        transform.Rotate(0f, 0f, 90f);

        PuzzleManager.Instance.RegisterSolved(puzzleId);
        Debug.Log("[Puzzle_HiddenKey] Solved!");
    }
}
