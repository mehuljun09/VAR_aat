using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Puzzle 3 — Object Arrangement.
/// The player must drag/place objects into the correct snap slots on a board or shelf.
/// Each slot accepts one specific object by tag or name.
///
/// SETUP:
///  1. Create 3 (or more) empty GameObjects as "slots" — position them on a board/shelf.
///  2. Add a Collider (Is Trigger = true) to each slot.
///  3. Create matching "piece" objects the player can pick up.
///     - Add InteractableObject, set isPickable = true.
///     - Tag each piece distinctly (e.g. "PieceA", "PieceB", "PieceC").
///  4. Attach THIS script to the board/parent GameObject.
///  5. Populate the slots list in the Inspector.
///  6. Puzzle is solved when all slots are filled correctly.
/// </summary>
public class Puzzle_ObjectArrange : MonoBehaviour
{
    [System.Serializable]
    public class PuzzleSlot
    {
        public Transform slotTransform;       // where the piece snaps to
        public string    requiredTag;         // tag the piece must have
        [HideInInspector]
        public bool      isFilled = false;
    }

    [Header("Config")]
    public List<PuzzleSlot> slots = new List<PuzzleSlot>();
    public string puzzleId        = "ObjectArrange";
    public float  snapDistance    = 0.5f;    // how close the player must get before snapping

    [Header("Visuals")]
    public GameObject solvedEffect;

    private bool isSolved = false;

    // Objects currently being "held" (managed externally by XR or mouse drag controller)
    // This dictionary maps a piece transform → the slot it's been placed in (or null)
    private Dictionary<Transform, PuzzleSlot> placedPieces = new Dictionary<Transform, PuzzleSlot>();

    // ─── Called each frame by whichever controller is dragging a piece ────────

    /// <summary>
    /// Call this from your player/XR controller when a held object is released.
    /// The method checks if it's near a valid slot and snaps it in.
    /// </summary>
    public void TryPlacePiece(Transform piece)
    {
        if (isSolved) return;
        if (GameManager.Instance != null && !GameManager.Instance.IsPlaying) return;

        foreach (PuzzleSlot slot in slots)
        {
            if (slot.isFilled) continue;

            float dist = Vector3.Distance(piece.position, slot.slotTransform.position);
            if (dist > snapDistance) continue;

            // Check if the piece has the right tag
            if (!piece.CompareTag(slot.requiredTag))
            {
                UIManager.Instance?.ShowMessage("That doesn't fit here...");
                continue;
            }

            // Snap!
            SnapPiece(piece, slot);
            return;
        }
    }

    private void SnapPiece(Transform piece, PuzzleSlot slot)
    {
        slot.isFilled = true;
        placedPieces[piece] = slot;

        // Move piece to slot's exact position/rotation
        piece.position = slot.slotTransform.position;
        piece.rotation = slot.slotTransform.rotation;

        // Disable physics/pickup so it stays put
        Rigidbody rb = piece.GetComponent<Rigidbody>();
        if (rb != null) rb.isKinematic = true;

        InteractableObject ia = piece.GetComponent<InteractableObject>();
        if (ia != null) ia.isPickable = false;

        Debug.Log($"[ObjectArrange] Placed {piece.name} in slot for tag '{slot.requiredTag}'");

        CheckWinCondition();
    }

    private void CheckWinCondition()
    {
        foreach (PuzzleSlot slot in slots)
        {
            if (!slot.isFilled) return;   // not all filled yet
        }

        Solve();
    }

    private void Solve()
    {
        isSolved = true;
        if (solvedEffect != null) solvedEffect.SetActive(true);

        PuzzleManager.Instance.RegisterSolved(puzzleId);
        Debug.Log("[Puzzle_ObjectArrange] Solved!");
    }

    // ─── Visual debug: draw slot gizmos in editor ─────────────────────────────

    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        foreach (PuzzleSlot slot in slots)
        {
            if (slot.slotTransform == null) continue;
            Gizmos.DrawWireSphere(slot.slotTransform.position, snapDistance);
            Gizmos.DrawIcon(slot.slotTransform.position, "sv_icon_dot3_pix16_gizmo", true);
        }
    }
}
