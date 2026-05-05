using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Attach to the Ghost ("Guess") GameObject.
/// Catches the player when they get too close (proximity-based).
/// No need for collider overlap – checks distance every frame.
/// </summary>
public class GhostCatch : MonoBehaviour
{
    [Header("Scoreboard Scene")]
    [Tooltip("Exact name of the Scoreboard scene in Build Settings")]
    public string scoreboardSceneName = "Scoreboard";

    [Header("Catch Settings")]
    [Tooltip("Distance in units at which the ghost catches the player")]
    public float catchRadius = 3f;

    [Tooltip("Show a danger warning UI when ghost is within this distance")]
    public float warningRadius = 6f;

    [Tooltip("Seconds to freeze before loading scoreboard (dramatic pause)")]
    public float freezeDuration = 1.0f;

    // ── Internal ──────────────────────────────────────────────────
    private Transform  playerTransform;
    private bool       caught = false;
    private float      debugTimer = 0f;
    private Renderer   ghostRenderer; // actual visual mesh

    // Danger UI
    private GameObject dangerPanel;
    private UnityEngine.UI.Text dangerText;

    void Start()
    {
        // Try to find player by Tag first
        GameObject playerGO = GameObject.FindGameObjectWithTag("Player");

        // Fallback: find by common names if Tag not set
        if (playerGO == null)
        {
            string[] names = { "player", "Player", "PlayerArmature", "PlayerCapsule" };
            foreach (string n in names)
            {
                playerGO = GameObject.Find(n);
                if (playerGO != null)
                {
                    Debug.LogWarning($"[GhostCatch] Player found by name '{n}' — set Tag to 'Player'.");
                    break;
                }
            }
        }

        if (playerGO != null)
        {
            playerTransform = playerGO.transform;
            Debug.Log("[GhostCatch] Player found: " + playerGO.name);
        }
        else
        {
            Debug.LogError("[GhostCatch] CANNOT FIND PLAYER!");
        }

        // Find the ghost's visible mesh (SkinnedMeshRenderer or MeshRenderer)
        ghostRenderer = GetComponentInChildren<SkinnedMeshRenderer>();
        if (ghostRenderer == null)
            ghostRenderer = GetComponentInChildren<Renderer>();

        if (ghostRenderer != null)
            Debug.Log("[GhostCatch] Using renderer: " + ghostRenderer.name);
        else
            Debug.LogWarning("[GhostCatch] No renderer found — using transform.position");

        CreateDangerUI();
    }

    /// <summary>Returns the actual visual position of the ghost.</summary>
    Vector3 GetGhostPosition()
    {
        if (ghostRenderer != null)
            return ghostRenderer.bounds.center;
        return transform.position;
    }

    void Update()
    {
        if (caught) return;

        // If player was not found at Start, try again
        if (playerTransform == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p == null) p = GameObject.Find("player");
            if (p != null) playerTransform = p.transform;
            else return;
        }

        Vector3 ghostPos  = GetGhostPosition();
        Vector3 playerPos = playerTransform.position;

        // Use horizontal distance only (ignore Y height difference)
        float dist = Vector2.Distance(
            new Vector2(ghostPos.x, ghostPos.z),
            new Vector2(playerPos.x, playerPos.z));

        // Debug log every 2 seconds
        debugTimer += Time.deltaTime;
        if (debugTimer >= 2f)
        {
            debugTimer = 0f;
            Debug.Log($"[GhostCatch] Dist(XZ): {dist:F1} | Ghost Y:{ghostPos.y:F1} Player Y:{playerPos.y:F1}");
        }

        // ── Warning zone ──────────────────────────────────────────
        if (dangerPanel != null)
            dangerPanel.SetActive(dist <= warningRadius);

        // ── Catch zone ────────────────────────────────────────────
        if (dist <= catchRadius)
            StartCoroutine(CatchPlayer());
    }

    IEnumerator CatchPlayer()
    {
        caught = true;

        if (dangerPanel != null) dangerPanel.SetActive(false);

        Debug.Log("[GhostCatch] Player caught! Distance: " +
                  Vector3.Distance(transform.position, playerTransform.position));

        // Register lose state
        if (GameManager.Instance != null)
        {
            GameManager.Instance.HasKey = false;
            GameManager.Instance.StopTimerOnCatch();
        }

        // Dramatic slow-motion freeze
        Time.timeScale = 0.08f;
        yield return new WaitForSecondsRealtime(freezeDuration);
        Time.timeScale = 1f;

        // Release cursor
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible   = true;

        SceneManager.LoadScene(scoreboardSceneName);
    }

    // ── Danger warning UI ─────────────────────────────────────────
    void CreateDangerUI()
    {
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null) return;

        dangerPanel = new GameObject("DangerWarning");
        dangerPanel.transform.SetParent(canvas.transform, false);

        var rt = dangerPanel.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 1f);
        rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot     = new Vector2(0.5f, 1f);
        rt.anchoredPosition = new Vector2(0, -20);
        rt.sizeDelta        = new Vector2(400, 55);

        var bg = dangerPanel.AddComponent<UnityEngine.UI.Image>();
        bg.color = new Color(0.6f, 0f, 0f, 0.75f);

        var txtGO = new GameObject("DangerText");
        txtGO.transform.SetParent(dangerPanel.transform, false);
        var trt = txtGO.AddComponent<RectTransform>();
        trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one;
        trt.offsetMin = Vector2.zero; trt.offsetMax = Vector2.zero;

        dangerText = txtGO.AddComponent<UnityEngine.UI.Text>();
        dangerText.text      = " THE GHOST IS NEAR!";
        dangerText.font      = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        dangerText.fontSize  = 24;
        dangerText.fontStyle = FontStyle.Bold;
        dangerText.alignment = TextAnchor.MiddleCenter;
        dangerText.color     = new Color(1f, 0.85f, 0.2f, 1f);

        dangerPanel.SetActive(false);
    }

    // ── Debug: draw radii in Scene view ──────────────────────────
    void OnDrawGizmosSelected()
    {
        // Warning radius (yellow)
        Gizmos.color = new Color(1f, 1f, 0f, 0.3f);
        Gizmos.DrawSphere(transform.position, warningRadius);

        // Catch radius (red)
        Gizmos.color = new Color(1f, 0f, 0f, 0.5f);
        Gizmos.DrawSphere(transform.position, catchRadius);
    }
}
