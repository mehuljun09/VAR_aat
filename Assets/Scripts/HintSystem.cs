using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Hint System — gives the player contextual tips based on:
///   1. Which puzzles are unsolved.
///   2. How much time is left.
///   3. A cooldown so hints aren't spammed.
///
/// SETUP:
///  1. Attach to an empty GameObject "HintSystem".
///  2. Wire the "Get Hint" UI button → HintSystem.RequestHint().
///  3. Populate hints in the Inspector or leave the defaults.
///  4. The UIManager.ShowHint(text) call below drives the UI display.
/// </summary>
public class HintSystem : MonoBehaviour
{
    public static HintSystem Instance { get; private set; }

    [Header("Cooldown")]
    [Tooltip("Seconds the player must wait between hints")]
    public float hintCooldown = 30f;

    [Header("Urgency thresholds")]
    public float urgentTimeThreshold = 60f;   // seconds remaining — show stronger hints

    [Header("Hints per puzzle (index-matched to PuzzleManager.puzzleId order)")]
    [Tooltip("Populate in Inspector. Each entry = one unsolved puzzle hint.")]
    public List<string> puzzleHints = new List<string>()
    {
        "Hint: Look inside the book on the shelf — something might be tucked away.",
        "Hint: The code has four digits. Notice anything on the paintings on the wall?",
        "Hint: Match the symbols on each object to the shapes drawn on the board."
    };

    [Header("Urgency hints (shown when time is running low)")]
    public List<string> urgentHints = new List<string>()
    {
        "You're running out of time! Focus on the key first.",
        "Less than a minute! Use everything in your inventory.",
        "Hurry — check the keypad immediately!"
    };

    // State
    private float   lastHintTime     = -999f;
    private int     solvedCount      = 0;
    private int     totalPuzzles     = 3;
    private int     urgentHintIndex  = 0;

    // ─── Unity lifecycle ──────────────────────────────────────────────────────

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    // ─── Called by PuzzleManager when a puzzle is solved ─────────────────────

    public void UpdateProgress(int solved, int total)
    {
        solvedCount  = solved;
        totalPuzzles = total;
    }

    // ─── Called by "Hint" button in UI ────────────────────────────────────────

    public void RequestHint()
    {
        if (GameManager.Instance != null && !GameManager.Instance.IsPlaying)
        {
            UIManager.Instance?.ShowHint("The game isn't running.");
            return;
        }

        float now = Time.time;
        float wait = hintCooldown - (now - lastHintTime);

        if (wait > 0f)
        {
            UIManager.Instance?.ShowMessage($"Next hint available in {Mathf.CeilToInt(wait)}s.");
            return;
        }

        lastHintTime = now;
        string hint  = ChooseHint();
        UIManager.Instance?.ShowHint(hint);
        Debug.Log($"[HintSystem] Hint given: {hint}");
    }

    // ─── Hint selection logic ─────────────────────────────────────────────────

    private string ChooseHint()
    {
        float timeLeft = GameManager.Instance != null ? GameManager.Instance.TimeRemaining : 999f;

        // Show urgent hints when time is critical
        if (timeLeft <= urgentTimeThreshold && urgentHints.Count > 0)
        {
            string uHint = urgentHints[urgentHintIndex % urgentHints.Count];
            urgentHintIndex++;
            return uHint;
        }

        // Otherwise, give a hint for the first unsolved puzzle
        // puzzleHints[0] → puzzle 0, puzzleHints[1] → puzzle 1, etc.
        int nextUnsolved = solvedCount;   // puzzles are solved in order
        if (nextUnsolved < puzzleHints.Count)
            return puzzleHints[nextUnsolved];

        return "You've nearly figured it all out — trust your instincts!";
    }

    // ─── Debug / Inspector helper ─────────────────────────────────────────────

    /// <summary>Force the cooldown to zero (useful in editor testing).</summary>
    [ContextMenu("Reset Cooldown")]
    public void ResetCooldown() => lastHintTime = -999f;
}
