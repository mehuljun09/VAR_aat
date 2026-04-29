using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class PuzzleManager : MonoBehaviour
{
    public static PuzzleManager Instance { get; private set; }

    [Header("Configuration")]
    public int totalPuzzles = 3;

    [Header("Events")]
    public UnityEvent OnPuzzleSolved;
    public UnityEvent OnAllPuzzlesSolved;

    private HashSet<string> solvedPuzzles = new HashSet<string>();

    public int  SolvedCount => solvedPuzzles.Count;
    public bool AllSolved   => solvedPuzzles.Count >= totalPuzzles;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    public void RegisterSolved(string puzzleId)
    {
        if (solvedPuzzles.Contains(puzzleId))
        {
            Debug.Log($"[PuzzleManager] '{puzzleId}' already solved.");
            return;
        }

        solvedPuzzles.Add(puzzleId);
        Debug.Log($"[PuzzleManager] '{puzzleId}' solved! ({solvedPuzzles.Count}/{totalPuzzles})");

        HintSystem.Instance?.UpdateProgress(solvedPuzzles.Count, totalPuzzles);
        UIManager.Instance?.ShowMessage($"Puzzle solved! {solvedPuzzles.Count}/{totalPuzzles} complete.");
        OnPuzzleSolved?.Invoke();

        if (AllSolved)
        {
            Debug.Log("[PuzzleManager] ALL puzzles solved!");
            OnAllPuzzlesSolved?.Invoke();
        }
    }

    public bool IsSolved(string puzzleId) => solvedPuzzles.Contains(puzzleId);

    public void Reset()
    {
        solvedPuzzles.Clear();
    }
}