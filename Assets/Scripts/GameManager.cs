using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Singleton. Controls game state: countdown timer, win/lose triggers.
/// Attach to an empty GameObject called "GameManager" in your scene.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Time Settings")]
    [Tooltip("Total seconds the player has to escape")]
    public float totalTime = 300f;          // 5 minutes

    [Header("Events — drag GameObjects here in Inspector")]
    public UnityEvent OnGameWin;
    public UnityEvent OnGameLose;
    public UnityEvent OnTimerTick;          // fires every second (drives UI)

    public float TimeRemaining { get; private set; }
    public bool  IsPlaying     { get; private set; }
    public bool  GameOver      { get; private set; }

    private float tickAccumulator;

    // ─── Unity lifecycle ───────────────────────────────────────────────────────

    void Awake()
    {
        // Enforce singleton
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        StartGame();
    }

    void Update()
    {
        if (!IsPlaying) return;

        TimeRemaining -= Time.deltaTime;
        tickAccumulator += Time.deltaTime;

        // Fire tick event once per second so UI can update cheaply
        if (tickAccumulator >= 1f)
        {
            tickAccumulator -= 1f;
            OnTimerTick?.Invoke();
        }

        if (TimeRemaining <= 0f)
        {
            TimeRemaining = 0f;
            TriggerLose();
        }
    }

    // ─── Public API ───────────────────────────────────────────────────────────

    public void StartGame()
    {
        TimeRemaining   = totalTime;
        IsPlaying       = true;
        GameOver        = false;
        tickAccumulator = 0f;
    }

    public void PauseGame()  => IsPlaying = false;
    public void ResumeGame() => IsPlaying = true;

    /// <summary>Called by DoorController when all puzzles are solved.</summary>
    public void TriggerWin()
    {
        if (GameOver) return;
        IsPlaying = false;
        GameOver  = true;
        Debug.Log($"[GameManager] Player WON with {TimeRemaining:F0}s remaining.");
        OnGameWin?.Invoke();
    }

    /// <summary>Called when the timer runs out.</summary>
    public void TriggerLose()
    {
        if (GameOver) return;
        IsPlaying = false;
        GameOver  = true;
        Debug.Log("[GameManager] Player LOST — time expired.");
        OnGameLose?.Invoke();
    }

    /// <summary>Returns MM:SS formatted string for UI.</summary>
    public string GetFormattedTime()
    {
        int minutes = Mathf.FloorToInt(TimeRemaining / 60f);
        int seconds = Mathf.FloorToInt(TimeRemaining % 60f);
        return $"{minutes:00}:{seconds:00}";
    }

    /// <summary>Add bonus time (e.g. reward for fast solve).</summary>
    public void AddTime(float seconds)
    {
        TimeRemaining = Mathf.Min(TimeRemaining + seconds, totalTime);
    }
}
