using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/// <summary>
/// Runtime component. UI is built in the Editor via ResultSceneSetupEditor.
/// Start() reads GameManager.HasKey and updates colors/text accordingly.
/// </summary>
public class ResultSceneSetup : MonoBehaviour
{
    [Header("Scene Names")]
    public string mainMenuSceneName = "MainMnu";
    public string gameSceneName     = "Scene 00";

    [Header("Editor Preview")]
    [Tooltip("Toggle this to preview win/lose colors in the Editor (no effect at runtime)")]
    public bool previewAsWin = false;

    // ── Runtime ──────────────────────────────────────────────────
    void Start()
    {
        bool won = GameManager.Instance != null && GameManager.Instance.HasKey;
        ApplyState(won);

        // Rewire buttons
        Button leftBtn  = FindBtn("LeftButton");
        Button rightBtn = FindBtn("RightButton");

        if (leftBtn != null)
        {
            leftBtn.onClick.RemoveAllListeners();
            leftBtn.onClick.AddListener(() =>
            {
                if (GameManager.Instance != null) GameManager.Instance.HasKey = false;
                SceneManager.LoadScene(gameSceneName);
            });
        }

        if (rightBtn != null)
        {
            rightBtn.onClick.RemoveAllListeners();
            rightBtn.onClick.AddListener(() =>
            {
                if (GameManager.Instance != null) GameManager.Instance.HasKey = false;
                SceneManager.LoadScene(mainMenuSceneName);
            });
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.L))
        {
            if (GameManager.Instance != null) GameManager.Instance.HasKey = false;
            SceneManager.LoadScene(gameSceneName);
        }
        if (Input.GetKeyDown(KeyCode.R))
        {
            if (GameManager.Instance != null) GameManager.Instance.HasKey = false;
            SceneManager.LoadScene(mainMenuSceneName);
        }
    }

    // Updates text/colors at runtime based on win state
    void ApplyState(bool won)
    {
        SetImageColor("Background",   won ? new Color(0.08f,0.12f,0.05f,1f) : new Color(0.04f,0.04f,0.06f,1f));
        SetImageColor("ColorOverlay", won ? new Color(0.6f,0.8f,0f,0.08f)   : new Color(0.6f,0f,0f,0.2f));
        SetTextContent("ResultText",  won ? "YOU ESCAPED!" : "YOU FAILED...");
        SetTextColor("ResultText",    won ? new Color(0.4f,0.9f,0.3f,1f)    : new Color(0.9f,0.2f,0.2f,1f));
        SetTextColor("GameTitle",     won ? new Color(0.95f,0.85f,0.4f,1f)  : new Color(0.75f,0.2f,0.2f,1f));
        SetTextContent("LeftLabel",   won ? "PLAY AGAIN" : "TRY AGAIN");
    }

    // ── Called by Editor tool ─────────────────────────────────────
    public void BuildUI()
    {
        // Canvas
        GameObject canvasGO = MakeAndRegister("ResultCanvas");
        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode  = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        CanvasScaler sc = canvasGO.AddComponent<CanvasScaler>();
        sc.uiScaleMode         = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        sc.referenceResolution = new Vector2(1920, 1080);
        sc.matchWidthOrHeight  = 0.5f;
        canvasGO.AddComponent<GraphicRaycaster>();

        // Background (default = lose state)
        Stretch(MakeChild("Background", canvasGO.transform))
            .AddComponent<Image>().color = new Color(0.04f, 0.04f, 0.06f, 1f);

        Stretch(MakeChild("ColorOverlay", canvasGO.transform))
            .AddComponent<Image>().color = new Color(0.6f, 0f, 0f, 0.2f);

        // Game title
        Text titleTxt = AddText(MakeChild("GameTitle", canvasGO.transform),
            new Vector2(0.5f,1f), new Vector2(0.5f,1f), new Vector2(0.5f,1f),
            new Vector2(0,-70), new Vector2(800,130));
        titleTxt.text = "FIND the WAY"; titleTxt.fontSize = 80;
        titleTxt.fontStyle = FontStyle.Bold;
        titleTxt.color = new Color(0.75f, 0.2f, 0.2f, 1f); // updated at runtime

        // Result text
        Text resultTxt = AddText(MakeChild("ResultText", canvasGO.transform),
            new Vector2(0.5f,0.5f), new Vector2(0.5f,0.5f), new Vector2(0.5f,0.5f),
            new Vector2(0,80), new Vector2(700,120));
        resultTxt.text = "YOU FAILED..."; resultTxt.fontSize = 64;
        resultTxt.fontStyle = FontStyle.Bold;
        resultTxt.color = new Color(0.9f, 0.2f, 0.2f, 1f); // updated at runtime

        // Separator
        Place(MakeChild("Separator", canvasGO.transform),
            new Vector2(0.5f,0.5f), new Vector2(0.5f,0.5f), new Vector2(0.5f,0.5f),
            new Vector2(0,20), new Vector2(400,2))
            .AddComponent<Image>().color = new Color(0.7f, 0.6f, 0.2f, 0.6f);

        // Left button (TRY AGAIN / PLAY AGAIN)
        MakeButton(canvasGO.transform, "LeftButton", "LeftLabel", "TRY AGAIN",
            new Vector2(-130,-60), new Vector2(220,65),
            new Color(0.55f,0.05f,0.05f,1f), new Color(0.8f,0.1f,0.1f,1f),
            new Color(0.95f,0.85f,0.5f,1f));

        // Right button (RETURN)
        MakeButton(canvasGO.transform, "RightButton", "RightLabel", "RETURN",
            new Vector2(130,-60), new Vector2(220,65),
            new Color(0.1f,0.3f,0.55f,1f), new Color(0.2f,0.5f,0.8f,1f),
            new Color(0.85f,0.9f,1f,1f));

        // Control hint
        MakeLabel(canvasGO.transform, "ControlHint", "PRESS 'L' OR 'R' TO SELECT",
            new Vector2(0.5f,0f), new Vector2(0.5f,0f), new Vector2(0.5f,0f),
            new Vector2(0,30), new Vector2(500,40), 18, new Color(0.7f,0.7f,0.7f,0.5f));

        // Version
        MakeLabel(canvasGO.transform, "VersionText", "VERSION 1.0.3",
            Vector2.right, Vector2.right, Vector2.right,
            new Vector2(-20,20), new Vector2(150,30), 14,
            new Color(0.6f,0.6f,0.6f,0.4f), TextAnchor.MiddleRight);

        // Camera
        if (FindObjectOfType<Camera>() == null)
        {
            GameObject camGO = MakeAndRegister("Main Camera");
            camGO.tag = "MainCamera";
            Camera cam = camGO.AddComponent<Camera>();
            cam.clearFlags      = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.04f, 0.04f, 0.06f, 1f);
            cam.cullingMask     = 0;
            cam.depth           = -1;
            camGO.AddComponent<AudioListener>();
        }

        // EventSystem
        if (FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            GameObject es = MakeAndRegister("EventSystem");
            es.AddComponent<UnityEngine.EventSystems.EventSystem>();
            es.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        }

        // Apply editor preview state
        if (previewAsWin) ApplyState(true);

        DirtyScene();
        Debug.Log("[ResultSceneSetup] UI generated in Editor.");
    }

    // ── Helpers ───────────────────────────────────────────────────
    Button FindBtn(string n)
    {
        foreach (Button b in FindObjectsOfType<Button>(true))
            if (b.name == n) return b;
        return null;
    }

    void SetImageColor(string n, Color c)
    {
        GameObject go = GameObject.Find(n);
        if (go != null) { Image img = go.GetComponent<Image>(); if (img) img.color = c; }
    }

    void SetTextContent(string n, string content)
    {
        GameObject go = GameObject.Find(n);
        if (go != null) { Text txt = go.GetComponent<Text>(); if (txt) txt.text = content; }
    }

    void SetTextColor(string n, Color c)
    {
        GameObject go = GameObject.Find(n);
        if (go != null) { Text txt = go.GetComponent<Text>(); if (txt) txt.color = c; }
    }

    void MakeButton(Transform parent, string btnName, string lblName, string label,
        Vector2 pos, Vector2 size, Color normal, Color hover, Color txtColor)
    {
        GameObject btnGO = Place(MakeChild(btnName, parent),
            new Vector2(0.5f,0.5f), new Vector2(0.5f,0.5f), new Vector2(0.5f,0.5f), pos, size);
        btnGO.AddComponent<Image>().color = normal;
        Button btn = btnGO.AddComponent<Button>();
        ColorBlock cb = btn.colors;
        cb.normalColor = normal; cb.highlightedColor = hover;
        cb.pressedColor = normal * 0.6f; btn.colors = cb;

        Text t = AddText(MakeChild(lblName, btnGO.transform),
            Vector2.zero, Vector2.one, new Vector2(0.5f,0.5f), Vector2.zero, Vector2.zero);
        t.text = label; t.fontSize = 28; t.fontStyle = FontStyle.Bold; t.color = txtColor;
    }

    GameObject MakeAndRegister(string n)
    { var go = new GameObject(n); Reg(go, n); return go; }

    GameObject MakeChild(string n, Transform parent)
    {
        var go = new GameObject(n); Reg(go, n);
        go.transform.SetParent(parent, false);
        go.AddComponent<RectTransform>(); return go;
    }

    GameObject Stretch(GameObject go)
    {
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero; return go;
    }

    GameObject Place(GameObject go, Vector2 aMin, Vector2 aMax, Vector2 pivot, Vector2 pos, Vector2 size)
    {
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = aMin; rt.anchorMax = aMax; rt.pivot = pivot;
        rt.anchoredPosition = pos; rt.sizeDelta = size; return go;
    }

    Text AddText(GameObject go, Vector2 aMin, Vector2 aMax, Vector2 pivot, Vector2 pos, Vector2 size)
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
