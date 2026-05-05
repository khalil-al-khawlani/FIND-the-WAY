using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/// <summary>
/// Attach to an empty GameObject in the "lose _ result" scene.
/// Builds a Scoreboard UI in the Editor via ScoreboardSetupEditor.
/// At runtime Start() reads GameManager data and fills in real values.
/// </summary>
public class ScoreboardSetup : MonoBehaviour
{
    [Header("Scene Names")]
    public string mainMenuSceneName = "MainMnu";
    public string gameSceneName     = "Scene 00";

    [Header("Editor Preview")]
    [Tooltip("Preview values shown when building UI in Editor (not used at runtime)")]
    public bool  previewAsWin   = true;
    public float previewTime    = 47.3f;
    public int   previewScore   = 5270;

    // ── Runtime ──────────────────────────────────────────────────
    void Start()
    {
        // Prevent duplicate components
        if (FindObjectsOfType<ScoreboardSetup>().Length > 1)
        {
            Destroy(this); return;
        }

        // Build UI if not already in scene (safety fallback)
        if (GameObject.Find("ScoreboardCanvas") == null)
            BuildUI();

        bool  won;
        float time;
        int   score;

        if (GameManager.Instance != null)
        {
            // Real data from game flow
            won   = GameManager.Instance.HasKey;
            time  = GameManager.Instance.ElapsedTime;
            score = GameManager.Instance.Score;
        }
        else
        {
            // No GameManager (scene opened directly) - use preview values
            won   = previewAsWin;
            time  = previewTime;
            score = previewScore;
        }

        ApplyData(won, time, score);

        // Rewire buttons
        Button left  = FindBtn("PlayAgainButton");
        Button right = FindBtn("MainMenuButton");

        if (left != null)
        {
            left.onClick.RemoveAllListeners();
            left.onClick.AddListener(() =>
            {
                if (GameManager.Instance != null) GameManager.Instance.ResetGame();
                SceneManager.LoadScene(gameSceneName);
            });
        }

        if (right != null)
        {
            right.onClick.RemoveAllListeners();
            right.onClick.AddListener(() =>
            {
                if (GameManager.Instance != null) GameManager.Instance.ResetGame();
                SceneManager.LoadScene(mainMenuSceneName);
            });
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            if (GameManager.Instance != null) GameManager.Instance.ResetGame();
            SceneManager.LoadScene(gameSceneName);
        }
        if (Input.GetKeyDown(KeyCode.M))
        {
            if (GameManager.Instance != null) GameManager.Instance.ResetGame();
            SceneManager.LoadScene(mainMenuSceneName);
        }
    }

    // ── Apply data to UI elements ─────────────────────────────────
    void ApplyData(bool won, float time, int score)
    {
        // Status text + color
        string statusStr  = won ? "KEY FOUND!" : "KEY NOT FOUND";
        Color  statusColor = won ? new Color(0.3f,0.9f,0.3f,1f) : new Color(0.9f,0.25f,0.25f,1f);
        SetText("StatusText",   statusStr);
        SetTextColor("StatusText", statusColor);

        // Background tint
        SetImageColor("BgOverlay", won
            ? new Color(0.05f, 0.2f, 0.05f, 0.5f)
            : new Color(0.2f,  0.0f, 0.0f,  0.5f));

        // Time
        int   min = Mathf.FloorToInt(time / 60f);
        int   sec = Mathf.FloorToInt(time % 60f);
        SetText("TimeValue", $"{min:00}:{sec:00}");

        // Score
        SetText("ScoreValue", score.ToString("N0"));

        // Grade
        string grade; Color gradeColor;
        if      (score >= 8000) { grade = "S"; gradeColor = new Color(1f,0.85f,0.1f,1f); }
        else if (score >= 6000) { grade = "A"; gradeColor = new Color(0.4f,0.9f,0.3f,1f); }
        else if (score >= 4000) { grade = "B"; gradeColor = new Color(0.3f,0.7f,0.9f,1f); }
        else if (score >= 2000) { grade = "C"; gradeColor = new Color(0.9f,0.6f,0.2f,1f); }
        else                    { grade = "F"; gradeColor = new Color(0.9f,0.2f,0.2f,1f); }
        SetText("GradeValue", grade);
        SetTextColor("GradeValue", gradeColor);
    }

    // ── Called by Editor tool ─────────────────────────────────────
    public void BuildUI()
    {
        // Canvas
        GameObject canvasGO = MakeAndRegister("ScoreboardCanvas");
        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode   = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        CanvasScaler sc = canvasGO.AddComponent<CanvasScaler>();
        sc.uiScaleMode         = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        sc.referenceResolution = new Vector2(1920, 1080);
        sc.matchWidthOrHeight  = 0.5f;
        canvasGO.AddComponent<GraphicRaycaster>();

        // ── Background ──
        Stretch(MakeChild("Background", canvasGO.transform))
            .AddComponent<Image>().color = new Color(0.05f, 0.05f, 0.08f, 1f);

        // BgOverlay (win/lose tint, updated at runtime)
        Stretch(MakeChild("BgOverlay", canvasGO.transform))
            .AddComponent<Image>().color = new Color(0.2f, 0f, 0f, 0.5f);

        // ── Title ──
        Text title = AddText(MakeChild("GameTitle", canvasGO.transform),
            new Vector2(0.5f,1f), new Vector2(0.5f,1f), new Vector2(0.5f,1f),
            new Vector2(0,-60), new Vector2(800,110));
        title.text = "FIND the WAY"; title.fontSize = 72;
        title.fontStyle = FontStyle.Bold;
        title.color = new Color(0.85f, 0.75f, 0.4f, 1f);

        // ── SCOREBOARD label ──
        Text sbLabel = AddText(MakeChild("ScoreboardLabel", canvasGO.transform),
            new Vector2(0.5f,1f), new Vector2(0.5f,1f), new Vector2(0.5f,1f),
            new Vector2(0,-165), new Vector2(500,50));
        sbLabel.text = "— SCOREBOARD —"; sbLabel.fontSize = 26;
        sbLabel.color = new Color(0.7f, 0.6f, 0.3f, 0.8f);

        // ── Status ──
        Text status = AddText(MakeChild("StatusText", canvasGO.transform),
            new Vector2(0.5f,0.5f), new Vector2(0.5f,0.5f), new Vector2(0.5f,0.5f),
            new Vector2(0,160), new Vector2(600,80));
        status.text = previewAsWin ? "KEY FOUND!" : "KEY NOT FOUND";
        status.fontSize = 52; status.fontStyle = FontStyle.Bold;
        status.color = previewAsWin
            ? new Color(0.3f,0.9f,0.3f,1f)
            : new Color(0.9f,0.25f,0.25f,1f);

        // ── Card panel ──
        GameObject card = Place(MakeChild("ScoreCard", canvasGO.transform),
            new Vector2(0.5f,0.5f), new Vector2(0.5f,0.5f), new Vector2(0.5f,0.5f),
            new Vector2(0,10), new Vector2(520,200));
        card.AddComponent<Image>().color = new Color(0.1f, 0.1f, 0.15f, 0.8f);

        // Time row
        MakeStatRow(card.transform, "TimeRow",  "TIME",  "TimeValue",
            previewAsWin ? FormatTime(previewTime) : "--:--",
            new Vector2(0,55), new Color(0.7f,0.85f,1f,1f));

        // Score row
        MakeStatRow(card.transform, "ScoreRow", "SCORE", "ScoreValue",
            previewAsWin ? previewScore.ToString("N0") : "0",
            new Vector2(0,0), new Color(1f,0.85f,0.3f,1f));

        // Grade row
        MakeStatRow(card.transform, "GradeRow", "GRADE", "GradeValue",
            previewAsWin ? CalcGrade(previewScore) : "F",
            new Vector2(0,-55), new Color(0.4f,0.9f,0.3f,1f));

        // ── Buttons ──
        MakeButton(canvasGO.transform, "PlayAgainButton", "TRY AGAIN",
            new Vector2(-145,-130), new Vector2(250,65),
            new Color(0.55f,0.05f,0.05f,1f), new Color(0.8f,0.1f,0.1f,1f),
            new Color(0.95f,0.85f,0.5f,1f));

        MakeButton(canvasGO.transform, "MainMenuButton", "MAIN MENU",
            new Vector2(145,-130), new Vector2(250,65),
            new Color(0.1f,0.3f,0.55f,1f), new Color(0.2f,0.5f,0.8f,1f),
            new Color(0.85f,0.9f,1f,1f));

        // ── Hint ──
        MakeLabel(canvasGO.transform, "HintText",
            "PRESS 'R' TO RETRY   |   'M' FOR MENU",
            new Vector2(0.5f,0f), new Vector2(0.5f,0f), new Vector2(0.5f,0f),
            new Vector2(0,30), new Vector2(600,35), 16,
            new Color(0.6f,0.6f,0.6f,0.5f));

        // ── Version ──
        MakeLabel(canvasGO.transform, "VersionText", "VERSION 1.0.3",
            Vector2.right, Vector2.right, Vector2.right,
            new Vector2(-20,20), new Vector2(150,30), 14,
            new Color(0.5f,0.5f,0.5f,0.4f), TextAnchor.MiddleRight);

        // ── Camera ──
        if (FindObjectOfType<Camera>() == null)
        {
            GameObject camGO = MakeAndRegister("Main Camera");
            camGO.tag = "MainCamera";
            Camera cam = camGO.AddComponent<Camera>();
            cam.clearFlags      = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.05f,0.05f,0.08f,1f);
            cam.cullingMask     = 0; cam.depth = -1;
            camGO.AddComponent<AudioListener>();
        }

        // ── EventSystem ──
        if (FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            GameObject es = MakeAndRegister("EventSystem");
            es.AddComponent<UnityEngine.EventSystems.EventSystem>();
            es.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        }

        DirtyScene();
        Debug.Log("[ScoreboardSetup] Scoreboard UI built in Editor.");
    }

    // ── UI Helpers ────────────────────────────────────────────────
    void MakeStatRow(Transform parent, string rowName, string label, string valueName,
                     string valueContent, Vector2 pos, Color valueColor)
    {
        GameObject row = Place(MakeChild(rowName, parent),
            new Vector2(0.5f,0.5f), new Vector2(0.5f,0.5f), new Vector2(0.5f,0.5f),
            pos, new Vector2(480, 44));

        // Label (left)
        Text lbl = AddText(MakeChild("Label", row.transform),
            new Vector2(0f,0f), new Vector2(0.45f,1f), new Vector2(0f,0.5f),
            Vector2.zero, Vector2.zero);
        lbl.text = label; lbl.fontSize = 22;
        lbl.alignment = TextAnchor.MiddleLeft;
        lbl.color = new Color(0.7f,0.7f,0.7f,0.9f);

        // Value (right)
        Text val = AddText(MakeChild(valueName, row.transform),
            new Vector2(0.5f,0f), new Vector2(1f,1f), new Vector2(1f,0.5f),
            Vector2.zero, Vector2.zero);
        val.text = valueContent; val.fontSize = 26; val.fontStyle = FontStyle.Bold;
        val.alignment = TextAnchor.MiddleRight;
        val.color = valueColor;
    }

    void MakeButton(Transform parent, string btnName, string label,
        Vector2 pos, Vector2 size, Color normal, Color hover, Color txtColor)
    {
        GameObject btnGO = Place(MakeChild(btnName, parent),
            new Vector2(0.5f,0.5f), new Vector2(0.5f,0.5f), new Vector2(0.5f,0.5f),
            pos, size);
        btnGO.AddComponent<Image>().color = normal;
        Button btn = btnGO.AddComponent<Button>();
        ColorBlock cb = btn.colors;
        cb.normalColor = normal; cb.highlightedColor = hover;
        cb.pressedColor = normal * 0.6f; btn.colors = cb;

        Text t = AddText(MakeChild("Label", btnGO.transform),
            Vector2.zero, Vector2.one, new Vector2(0.5f,0.5f),
            Vector2.zero, Vector2.zero);
        t.text = label; t.fontSize = 24; t.fontStyle = FontStyle.Bold; t.color = txtColor;
    }

    // ── Utility helpers ───────────────────────────────────────────
    Button FindBtn(string n)
    {
        foreach (Button b in FindObjectsOfType<Button>(true))
            if (b.name == n) return b;
        return null;
    }

    void SetText(string n, string content)
    {
        GameObject go = GameObject.Find(n);
        if (go) { Text t = go.GetComponent<Text>(); if (t) t.text = content; }
    }

    void SetTextColor(string n, Color c)
    {
        GameObject go = GameObject.Find(n);
        if (go) { Text t = go.GetComponent<Text>(); if (t) t.color = c; }
    }

    void SetImageColor(string n, Color c)
    {
        GameObject go = GameObject.Find(n);
        if (go) { Image img = go.GetComponent<Image>(); if (img) img.color = c; }
    }

    string FormatTime(float t)
    {
        int m = Mathf.FloorToInt(t / 60f), s = Mathf.FloorToInt(t % 60f);
        return $"{m:00}:{s:00}";
    }

    string CalcGrade(int s)
    {
        if (s >= 8000) return "S";
        if (s >= 6000) return "A";
        if (s >= 4000) return "B";
        if (s >= 2000) return "C";
        return "F";
    }

    // ── Create/Register helpers ───────────────────────────────────
    GameObject MakeAndRegister(string n) { var go = new GameObject(n); Reg(go,n); return go; }

    GameObject MakeChild(string n, Transform parent)
    {
        var go = new GameObject(n); Reg(go,n);
        go.transform.SetParent(parent, false);
        go.AddComponent<RectTransform>(); return go;
    }

    GameObject Stretch(GameObject go)
    {
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero; return go;
    }

    GameObject Place(GameObject go, Vector2 aMin, Vector2 aMax, Vector2 pivot,
                     Vector2 pos, Vector2 size)
    {
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = aMin; rt.anchorMax = aMax; rt.pivot = pivot;
        rt.anchoredPosition = pos; rt.sizeDelta = size; return go;
    }

    Text AddText(GameObject go, Vector2 aMin, Vector2 aMax, Vector2 pivot,
                 Vector2 pos, Vector2 size)
    {
        Place(go, aMin, aMax, pivot, pos, size);
        Text t = go.AddComponent<Text>();
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.alignment = TextAnchor.MiddleCenter; return t;
    }

    void MakeLabel(Transform parent, string n, string content,
        Vector2 aMin, Vector2 aMax, Vector2 pivot, Vector2 pos, Vector2 size,
        int fontSize, Color color, TextAnchor align = TextAnchor.MiddleCenter)
    {
        Text t = AddText(MakeChild(n, parent), aMin, aMax, pivot, pos, size);
        t.text = content; t.fontSize = fontSize; t.color = color; t.alignment = align;
    }

    void Reg(GameObject go, string name)
    {
#if UNITY_EDITOR
        UnityEditor.Undo.RegisterCreatedObjectUndo(go, "Create " + name);
#endif
    }

    void DirtyScene()
    {
#if UNITY_EDITOR
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());
#endif
    }
}
