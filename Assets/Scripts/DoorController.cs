using System.Collections;
using UnityEngine;

/// <summary>
/// The final door.  Unlocks and opens when all puzzles are solved.
/// Wire PuzzleManager.OnAllPuzzlesSolved → DoorController.Unlock in the Inspector.
///
/// SETUP:
///  1. Place a door mesh in the scene (a quad or 3D door model).
///  2. Attach this script to the door root.
///  3. openRotation = how far the door swings open (e.g. Y: 90).
///  4. In Inspector: PuzzleManager.OnAllPuzzlesSolved → this.Unlock
///     and DoorController.OnDoorFullyOpen → GameManager.TriggerWin.
/// </summary>


public class DoorController : MonoBehaviour
{
    [Header("Animation")]
    [Tooltip("Target local rotation when the door is fully open")]
    public Vector3 openRotation    = new Vector3(0f, 90f, 0f);
    public float   openDuration    = 2.5f;     // seconds to swing open
    public AnimationCurve openCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip   unlockSound;
    public AudioClip   swingSound;

    [Header("Events")]
    public UnityEngine.Events.UnityEvent OnDoorUnlocked;   // plays audio etc.
    public UnityEngine.Events.UnityEvent OnDoorFullyOpen;  // triggers GameManager.TriggerWin

    [Header("Visuals")]
    public GameObject lockIndicator;   // e.g. a red padlock model
    public GameObject unlockedEffect;  // e.g. a particle burst

    private bool isUnlocked = false;
    private bool isOpen     = false;
    private Quaternion closedRotation;
    // void Start()
    // {
    // Invoke(nameof(Unlock), 2f);  // opens door 2 seconds after game starts
    // }
    void Awake()
    {
        closedRotation = transform.localRotation;
    }

    // ─── Called by PuzzleManager.OnAllPuzzlesSolved ───────────────────────────

    public void Unlock()
    {
        if (isUnlocked) return;
        isUnlocked = true;

        Debug.Log("[DoorController] Door unlocked!");

        // Visual feedback
        if (lockIndicator  != null) lockIndicator.SetActive(false);
        if (unlockedEffect != null) unlockedEffect.SetActive(true);

        // Audio
        if (audioSource != null && unlockSound != null)
            audioSource.PlayOneShot(unlockSound);

        OnDoorUnlocked?.Invoke();

        // Start swinging open after a brief pause
        StartCoroutine(OpenDoor());
    }

    // ─── Animation coroutine ──────────────────────────────────────────────────

    private IEnumerator OpenDoor()
    {
        yield return new WaitForSeconds(0.6f);   // dramatic pause

        if (audioSource != null && swingSound != null)
            audioSource.PlayOneShot(swingSound);

        Quaternion targetRotation = closedRotation * Quaternion.Euler(openRotation);
        float elapsed = 0f;

        while (elapsed < openDuration)
        {
            elapsed += Time.deltaTime;
            float t = openCurve.Evaluate(elapsed / openDuration);
            transform.localRotation = Quaternion.Lerp(closedRotation, targetRotation, t);
            yield return null;
        }

        transform.localRotation = targetRotation;
        isOpen = true;

        Debug.Log("[DoorController] Door fully open — player escaped!");
        OnDoorFullyOpen?.Invoke();    // → GameManager.TriggerWin
    }

    // ─── Optional: player walks through trigger ───────────────────────────────

    void OnTriggerEnter(Collider other)
    {
        if (!isOpen) return;
        if (!other.CompareTag("Player")) return;
        // Player actually walks through — belt and suspenders win condition
        GameManager.Instance?.TriggerWin();
    }
}
