using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    // ── Game State ────────────────────────────────────────────────
    public bool HasKey { get; set; }

    // ── Score / Timer ─────────────────────────────────────────────
    public float ElapsedTime  { get; private set; }
    public int   Score        { get; private set; }
    public bool  TimerRunning { get; private set; }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
    }

    void Update()
    {
        if (TimerRunning)
            ElapsedTime += Time.deltaTime;
    }

    /// <summary>Call this when the game scene starts.</summary>
    public void StartTimer()
    {
        ElapsedTime  = 0f;
        TimerRunning = true;
    }

    /// <summary>Call when player reaches the door (win).</summary>
    public void StopTimerAndCalcScore()
    {
        TimerRunning = false;
        int raw = 10000 - Mathf.RoundToInt(ElapsedTime) * 100;
        Score = Mathf.Max(raw, 0);
        Debug.Log($"[GameManager] Time: {ElapsedTime:F1}s  Score: {Score}");
    }

    /// <summary>Call when ghost catches the player (lose). Score forced to 0.</summary>
    public void StopTimerOnCatch()
    {
        TimerRunning = false;
        Score = 0;
        Debug.Log($"[GameManager] Player caught at {ElapsedTime:F1}s. Score: 0");
    }

    /// <summary>Reset everything for a new run.</summary>
    public void ResetGame()
    {
        HasKey      = false;
        ElapsedTime = 0f;
        Score       = 0;
        TimerRunning = false;
    }
}
