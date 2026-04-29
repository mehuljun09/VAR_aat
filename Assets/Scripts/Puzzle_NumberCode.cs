using UnityEngine;
using TMPro;  // TextMeshPro — add to project via Package Manager if missing

/// <summary>
/// Puzzle 2 — Number Code.
/// A keypad the player interacts with to enter a 4-digit code.
/// The correct code should be hinted at somewhere in the room (notes, clues, etc).
///
/// SETUP:
///  1. Build a keypad in the room (buttons 0–9 + Confirm + Clear).
///  2. Attach this script to the Keypad parent GameObject.
///  3. Assign displayText (a TextMeshPro component showing current input).
///  4. Set correctCode in the Inspector (e.g. "1473").
///  5. Wire each button's OnClick → PressKey(digit).
///  6. Wire Confirm button → ConfirmCode().
///  7. Wire Clear button → ClearInput().
/// </summary>
public class Puzzle_NumberCode : MonoBehaviour
{
    [Header("Config")]
    public string correctCode = "1473";      // set this in Inspector
    public string puzzleId    = "NumberCode";
    public int    maxDigits   = 4;

    [Header("UI")]
    [Tooltip("TextMeshPro component on the keypad display")]
    public TextMeshProUGUI displayText;

    [Header("Visuals")]
    public GameObject solvedEffect;
    public GameObject keypadLight;          // e.g. a red/green indicator light

    private string currentInput = "";
    private bool   isSolved     = false;

    void Start()
    {
        RefreshDisplay();
        SetLight(false);   // red = locked
    }

    // ─── Button callbacks (wire in Inspector) ─────────────────────────────────

    /// <summary>Call with "0"–"9" from each digit button's OnClick.</summary>
    public void PressKey(string digit)
    {
        if (isSolved) return;
        if (currentInput.Length >= maxDigits) return;

        currentInput += digit;
        RefreshDisplay();
    }

    public void ClearInput()
    {
        if (isSolved) return;
        currentInput = "";
        RefreshDisplay();
    }

    public void ConfirmCode()
    {
        if (isSolved) return;
        if (GameManager.Instance != null && !GameManager.Instance.IsPlaying) return;

        if (currentInput == correctCode)
        {
            Solve();
        }
        else
        {
            Debug.Log($"[NumberCode] Wrong code: {currentInput}");
            UIManager.Instance?.ShowMessage("Wrong code — try again!");
            currentInput = "";
            RefreshDisplay();

            // Small penalty: subtract 10 seconds
            GameManager.Instance?.AddTime(-10f);
        }
    }

    // ─── Internal helpers ─────────────────────────────────────────────────────

    private void Solve()
    {
        isSolved = true;
        SetLight(true);   // green

        if (solvedEffect != null) solvedEffect.SetActive(true);
        if (displayText  != null) displayText.text = "OPEN";

        PuzzleManager.Instance.RegisterSolved(puzzleId);
        Debug.Log("[Puzzle_NumberCode] Solved!");
    }

    private void RefreshDisplay()
    {
        if (displayText == null) return;

        // Show entered digits + underscores for remaining slots
        string display = currentInput;
        for (int i = currentInput.Length; i < maxDigits; i++) display += "_";
        displayText.text = display;
    }

    private void SetLight(bool green)
    {
        if (keypadLight == null) return;
        Renderer r = keypadLight.GetComponent<Renderer>();
        if (r == null) return;
        r.material.color = green ? Color.green : Color.red;
    }

    // Desktop fallback: click the keypad body to open a UI dialog
    void OnMouseDown()
    {
        UIManager.Instance?.ShowMessage("Use the keypad buttons to enter a code.");
    }
}
