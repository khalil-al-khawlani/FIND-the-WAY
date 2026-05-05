using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Attach to the Door GameObject (or its trigger collider parent).
/// Requires a Collider set as Trigger on the same GameObject.
///
/// Flow:
///   Player enters trigger → Press E
///     Has key  → door opens (rotation animation) → wait → load Scoreboard
///     No key   → show "You need the key!" message on screen
/// </summary>
public class DoorController : MonoBehaviour
{
    [Header("Door Settings")]
    [Tooltip("If true, player must have collected the key to open this door")]
    public bool requireKey = true;

    [Tooltip("Degrees the door rotates when opened (around Y axis)")]
    public float openAngle = 90f;

    [Tooltip("How fast the door swings open")]
    public float openSpeed = 2f;

    [Header("Scene Transition")]
    [Tooltip("Exact name of the Scoreboard scene in Build Settings")]
    public string scoreboardSceneName = "lose _ result";

    [Tooltip("Seconds to wait after door opens before loading next scene")]
    public float delayAfterOpen = 1.8f;

    [Header("Optional Animator")]
    [Tooltip("If you have an Animator on the door, assign it here. Otherwise uses rotation animation.")]
    public Animator doorAnimator;
    public string openTriggerName = "Open";

    // ── Internal ──────────────────────────────────────────────────
    private bool playerNearby  = false;
    private bool isOpen        = false;
    private bool isTransitioning = false;

    private Quaternion closedRotation;
    private Quaternion openRotation;

    // UI feedback
    private GameObject noKeyMessage;

    void Start()
    {
        closedRotation = transform.rotation;
        openRotation   = Quaternion.Euler(0, openAngle, 0) * closedRotation;

        CreateNoKeyUI();
    }

    void Update()
    {
        // Smoothly rotate if opened
        if (isOpen && doorAnimator == null)
        {
            transform.rotation = Quaternion.Lerp(
                transform.rotation, openRotation, Time.deltaTime * openSpeed);
        }

        if (!playerNearby || isTransitioning) return;

        if (Input.GetKeyDown(KeyCode.E))
            TryOpen();
    }

    // ── Trigger detection ─────────────────────────────────────────
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            playerNearby = true;
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
            HideNoKeyMessage();
        }
    }

    // ── Door logic ────────────────────────────────────────────────
    public void TryOpen()
    {
        if (isOpen) return;

        if (requireKey && (GameManager.Instance == null || !GameManager.Instance.HasKey))
        {
            ShowNoKeyMessage();
            Debug.Log("[DoorController] Player tried to open door without a key.");
            return;
        }

        OpenDoor();
    }

    void OpenDoor()
    {
        isOpen = true;
        HideNoKeyMessage();

        // Use Animator if assigned, otherwise use rotation
        if (doorAnimator != null)
            doorAnimator.SetTrigger(openTriggerName);

        // Disable door colliders so player can walk through
        foreach (Collider col in GetComponentsInChildren<Collider>())
            col.enabled = false;

        Debug.Log("[DoorController] Door opened! Loading scoreboard...");
        StartCoroutine(LoadScoreboardAfterDelay());
    }

    IEnumerator LoadScoreboardAfterDelay()
    {
        isTransitioning = true;

        // Stop the timer and calculate score when door is opened
        if (GameManager.Instance != null)
            GameManager.Instance.StopTimerAndCalcScore();

        yield return new WaitForSeconds(delayAfterOpen);

        SceneManager.LoadScene(scoreboardSceneName);
    }

    // ── "No Key" UI message ───────────────────────────────────────
    void CreateNoKeyUI()
    {
        // Find existing Canvas or create one
        Canvas existingCanvas = FindObjectOfType<Canvas>();
        Transform canvasTransform;

        if (existingCanvas != null)
        {
            canvasTransform = existingCanvas.transform;
        }
        else
        {
            GameObject cGO = new GameObject("DoorUICanvas");
            Canvas c = cGO.AddComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            cGO.AddComponent<UnityEngine.UI.CanvasScaler>();
            cGO.AddComponent<GraphicRaycaster>();
            canvasTransform = cGO.transform;
        }

        // Message panel
        noKeyMessage = new GameObject("NoKeyMessage");
        noKeyMessage.transform.SetParent(canvasTransform, false);

        RectTransform rt = noKeyMessage.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0f);
        rt.anchorMax = new Vector2(0.5f, 0f);
        rt.pivot     = new Vector2(0.5f, 0f);
        rt.anchoredPosition = new Vector2(0, 120);
        rt.sizeDelta        = new Vector2(500, 60);

        Image bg = noKeyMessage.AddComponent<Image>();
        bg.color = new Color(0.1f, 0.05f, 0.05f, 0.85f);

        // Text
        GameObject txtGO = new GameObject("Text");
        txtGO.transform.SetParent(noKeyMessage.transform, false);
        RectTransform trt = txtGO.AddComponent<RectTransform>();
        trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one;
        trt.offsetMin = Vector2.zero; trt.offsetMax = Vector2.zero;

        Text txt = txtGO.AddComponent<Text>();
        txt.text      = "🔑  You need the KEY to open this door!";
        txt.font      = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        txt.fontSize  = 22;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.color     = new Color(1f, 0.85f, 0.3f, 1f);

        noKeyMessage.SetActive(false);
    }

    void ShowNoKeyMessage()
    {
        if (noKeyMessage != null)
        {
            noKeyMessage.SetActive(true);
            StopAllCoroutines();
            StartCoroutine(HideMessageAfterDelay(2.5f));
        }
    }

    void HideNoKeyMessage()
    {
        if (noKeyMessage != null)
            noKeyMessage.SetActive(false);
    }

    IEnumerator HideMessageAfterDelay(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        HideNoKeyMessage();
    }
}
