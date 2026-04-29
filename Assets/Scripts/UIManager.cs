using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Drives all UI elements.
/// Attach to a Canvas GameObject called "UIManager".
///
/// SETUP — Create these UI children under your Canvas and assign them below:
///   timerText        → TextMeshProUGUI showing MM:SS
///   messageText      → TextMeshProUGUI (fades in/out for popups)
///   hintPanel        → Panel that slides in for hints
///   hintText         → TextMeshProUGUI inside hintPanel
///   examinePanel     → Panel for item examination
///   examineTitle     → TextMeshProUGUI (item name)
///   examineDesc      → TextMeshProUGUI (item description)
///   inventoryPanel   → Horizontal Layout Group for item slots
///   inventorySlots[] → Array of Image components (item slot icons)
///   winScreen        → Panel (default hidden)
///   loseScreen       → Panel (default hidden)
///   puzzleProgress   → TextMeshProUGUI "1/3 puzzles solved"
///
/// Wire events:
///   GameManager.OnTimerTick    → UIManager.RefreshTimer
///   InventorySystem.OnInventoryChanged → UIManager.RefreshInventory
///   GameManager.OnGameWin      → UIManager.ShowWinScreen
///   GameManager.OnGameLose     → UIManager.ShowLoseScreen
/// </summary>
public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("HUD")]
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI puzzleProgressText;

    [Header("Message popup")]
    public TextMeshProUGUI messageText;
    public float messageDuration = 3f;

    [Header("Hint panel")]
    public GameObject           hintPanel;
    public TextMeshProUGUI      hintText;
    public float                hintDisplayDuration = 6f;

    [Header("Examine panel")]
    public GameObject           examinePanel;
    public TextMeshProUGUI      examineTitle;
    public TextMeshProUGUI      examineDesc;

    [Header("Inventory")]
    public Image[] inventorySlots;   // array of Image UI elements

    [Header("End screens")]
    public GameObject winScreen;
    public GameObject loseScreen;
    public TextMeshProUGUI winTimeText;   // "Escaped with 02:13 remaining!"

    // Coroutine handles so we can cancel mid-flight
    private Coroutine messageCoroutine;
    private Coroutine hintCoroutine;

    // ─── Unity lifecycle ──────────────────────────────────────────────────────

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start()
    {
        // Hide overlays at start
        if (hintPanel    != null) hintPanel.SetActive(false);
        if (examinePanel != null) examinePanel.SetActive(false);
        if (winScreen    != null) winScreen.SetActive(false);
        if (loseScreen   != null) loseScreen.SetActive(false);
        if (messageText  != null) messageText.gameObject.SetActive(false);

        RefreshTimer();
        RefreshInventory();
    }

    // ─── Timer ────────────────────────────────────────────────────────────────

    /// <summary>Wire to GameManager.OnTimerTick.</summary>
    public void RefreshTimer()
    {
        if (timerText == null || GameManager.Instance == null) return;

        timerText.text = GameManager.Instance.GetFormattedTime();

        // Go red when under 60 seconds
        timerText.color = GameManager.Instance.TimeRemaining <= 60f
            ? Color.red
            : Color.white;
    }

    // ─── Puzzle progress ──────────────────────────────────────────────────────

    public void RefreshPuzzleProgress()
    {
        if (puzzleProgressText == null || PuzzleManager.Instance == null) return;
        puzzleProgressText.text =
            $"{PuzzleManager.Instance.SolvedCount}/{PuzzleManager.Instance.totalPuzzles} puzzles solved";
    }

    // ─── Inventory ────────────────────────────────────────────────────────────

    /// <summary>Wire to InventorySystem.OnInventoryChanged.</summary>
    public void RefreshInventory()
    {
        if (inventorySlots == null || InventorySystem.Instance == null) return;

        var items = InventorySystem.Instance.Items;
        for (int i = 0; i < inventorySlots.Length; i++)
        {
            if (inventorySlots[i] == null) continue;
            bool hasItem = i < items.Count;
            inventorySlots[i].enabled = hasItem;
            // If items have sprites, assign here:
            // inventorySlots[i].sprite = hasItem ? items[i].icon : null;
        }

        RefreshPuzzleProgress();
    }

    // ─── Message popup ────────────────────────────────────────────────────────

    public void ShowMessage(string msg)
    {
        if (messageText == null) { Debug.Log("[UI] " + msg); return; }

        if (messageCoroutine != null) StopCoroutine(messageCoroutine);
        messageCoroutine = StartCoroutine(ShowMessageRoutine(msg));
    }

    private IEnumerator ShowMessageRoutine(string msg)
    {
        messageText.text = msg;
        messageText.gameObject.SetActive(true);
        yield return new WaitForSeconds(messageDuration);
        messageText.gameObject.SetActive(false);
    }

    // ─── Hint panel ───────────────────────────────────────────────────────────

    public void ShowHint(string hint)
    {
        if (hintPanel == null) { ShowMessage(hint); return; }

        if (hintCoroutine != null) StopCoroutine(hintCoroutine);
        hintCoroutine = StartCoroutine(ShowHintRoutine(hint));
    }

    private IEnumerator ShowHintRoutine(string hint)
    {
        if (hintText != null) hintText.text = hint;
        hintPanel.SetActive(true);
        yield return new WaitForSeconds(hintDisplayDuration);
        hintPanel.SetActive(false);
    }

    // Button to close hint panel manually
    public void CloseHintPanel()
    {
        if (hintCoroutine != null) StopCoroutine(hintCoroutine);
        if (hintPanel != null) hintPanel.SetActive(false);
    }

    // ─── Examine popup ────────────────────────────────────────────────────────

    public void ShowExaminePopup(string name, string description)
    {
        if (examinePanel  == null) { ShowMessage($"{name}: {description}"); return; }
        if (examineTitle  != null) examineTitle.text = name;
        if (examineDesc   != null) examineDesc.text  = description;
        examinePanel.SetActive(true);
    }

    public void CloseExaminePanel()
    {
        if (examinePanel != null) examinePanel.SetActive(false);
    }

    // ─── End screens ──────────────────────────────────────────────────────────

    /// <summary>Wire to GameManager.OnGameWin.</summary>
    public void ShowWinScreen()
    {
        if (winScreen == null) return;
        winScreen.SetActive(true);

        if (winTimeText != null && GameManager.Instance != null)
            winTimeText.text = $"Escaped with {GameManager.Instance.GetFormattedTime()} remaining!";
    }

    /// <summary>Wire to GameManager.OnGameLose.</summary>
    public void ShowLoseScreen()
    {
        if (loseScreen != null) loseScreen.SetActive(true);
    }

    // ─── Restart (wire to Restart buttons) ───────────────────────────────────

    public void RestartGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
        );
    }
}
