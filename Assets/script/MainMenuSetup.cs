using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/// <summary>
/// Runtime component. UI is built in the Editor via MainMenuSetupEditor.
/// At Start() it rewires button onClick events (not serialized by Unity).
/// </summary>
public class MainMenuSetup : MonoBehaviour
{
    [Header("Scene Names")]
    [Tooltip("Exact name of the game scene as listed in Build Settings")]
    public string gameSceneName = "Scene 00";

    // ── Runtime ──────────────────────────────────────────────────
    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible   = true;

        // Rewire button (onClick lambdas are NOT serialized by Unity)
        Button startBtn = FindButtonInScene("StartGameButton");
        if (startBtn != null)
        {
            startBtn.onClick.RemoveAllListeners();
            startBtn.onClick.AddListener(() => StartGame(gameSceneName));
        }
        else
        {
            Debug.LogWarning("[MainMenuSetup] 'StartGameButton' not found. Generate UI first.");
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.A) || Input.GetButtonDown("Submit"))
            StartGame(gameSceneName);
    }

    void StartGame(string sceneName)
    {
        Debug.Log("[MainMenuSetup] Loading: " + sceneName);
        SceneManager.LoadScene(sceneName);
    }

    // ── Called by Editor tool ─────────────────────────────────────
    public void BuildUI()
    {
        // Canvas
        GameObject canvasGO = MakeAndRegister("MainMenuCanvas");
        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode  = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        CanvasScaler sc = canvasGO.AddComponent<CanvasScaler>();
        sc.uiScaleMode        = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        sc.referenceResolution = new Vector2(1920, 1080);
        sc.matchWidthOrHeight  = 0.5f;
        canvasGO.AddComponent<GraphicRaycaster>();

        // Background
        Stretch(MakeChild("Background", canvasGO.transform))
            .AddComponent<Image>().color = new Color(0.04f, 0.04f, 0.06f, 1f);

        // Vignette
        Stretch(MakeChild("VignetteOverlay", canvasGO.transform))
            .AddComponent<Image>().color = new Color(0.5f, 0f, 0f, 0.25f);

        // Title
        Text title = AddText(MakeChild("TitleText", canvasGO.transform),
            new Vector2(0.5f,1f), new Vector2(0.5f,1f), new Vector2(0.5f,1f),
            new Vector2(0,-80), new Vector2(900,150));
        title.text      = "FIND the WAY";
        title.fontSize  = 90;
        title.fontStyle = FontStyle.Bold;
        title.color     = new Color(0.85f, 0.75f, 0.4f, 1f);

        // Underline
        Place(MakeChild("TitleUnderline", canvasGO.transform),
            new Vector2(0.5f,1f), new Vector2(0.5f,1f), new Vector2(0.5f,1f),
            new Vector2(0,-230), new Vector2(500,3))
            .AddComponent<Image>().color = new Color(0.7f, 0.1f, 0.1f, 0.8f);

        // START GAME button
        GameObject btnGO = Place(MakeChild("StartGameButton", canvasGO.transform),
            new Vector2(0.5f,0.5f), new Vector2(0.5f,0.5f), new Vector2(0.5f,0.5f),
            new Vector2(0,20), new Vector2(380,70));
        btnGO.AddComponent<Image>().color = new Color(0.55f, 0.05f, 0.05f, 1f);
        Button btn = btnGO.AddComponent<Button>();
        ColorBlock cb = btn.colors;
        cb.normalColor      = new Color(0.55f, 0.05f, 0.05f, 1f);
        cb.highlightedColor = new Color(0.8f,  0.1f,  0.1f,  1f);
        cb.pressedColor     = new Color(0.3f,  0.02f, 0.02f, 1f);
        btn.colors = cb;

        Text btnTxt = AddText(MakeChild("ButtonLabel", btnGO.transform),
            Vector2.zero, Vector2.one, new Vector2(0.5f,0.5f),
            Vector2.zero, Vector2.zero);
        btnTxt.text      = "START GAME";
        btnTxt.fontSize  = 32;
        btnTxt.fontStyle = FontStyle.Bold;
        btnTxt.color     = new Color(0.95f, 0.85f, 0.6f, 1f);

        // Hints
        MakeLabel(canvasGO.transform, "HintText",
            "PRESS 'A' TO BEGIN THE SUFFERING",
            new Vector2(0.5f,0f), new Vector2(0.5f,0f), new Vector2(0.5f,0f),
            new Vector2(0,80), new Vector2(700,50), 22, new Color(0.8f,0.8f,0.8f,0.7f));

        MakeLabel(canvasGO.transform, "ConfirmText",
            "PRESS \"A\" TO CONFIRM",
            new Vector2(0.5f,0f), new Vector2(0.5f,0f), new Vector2(0.5f,0f),
            new Vector2(0,50), new Vector2(700,40), 18, new Color(0.7f,0.7f,0.7f,0.5f));

        MakeLabel(canvasGO.transform, "VersionText", "VERSION 1.0.3",
            Vector2.right, Vector2.right, Vector2.right,
            new Vector2(-20,20), new Vector2(150,30), 14,
            new Color(0.6f,0.6f,0.6f,0.5f), TextAnchor.MiddleRight);

        // Camera (required by Game view; Canvas is ScreenSpaceOverlay so no camera needed for UI)
        if (FindObjectOfType<Camera>() == null)
        {
            GameObject camGO = MakeAndRegister("Main Camera");
            camGO.tag = "MainCamera";
            Camera cam = camGO.AddComponent<Camera>();
            cam.clearFlags       = CameraClearFlags.SolidColor;
            cam.backgroundColor  = new Color(0.04f, 0.04f, 0.06f, 1f); // matches background
            cam.cullingMask      = 0; // renders nothing (UI is overlay)
            cam.depth            = -1;
            camGO.AddComponent<AudioListener>();
        }

        // EventSystem
        if (FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            GameObject es = MakeAndRegister("EventSystem");
            es.AddComponent<UnityEngine.EventSystems.EventSystem>();
            es.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        }

        DirtyScene();
        Debug.Log("[MainMenuSetup] UI generated in Editor.");
    }

    // ── Helpers ───────────────────────────────────────────────────
    Button FindButtonInScene(string n)
    {
        foreach (Button b in FindObjectsOfType<Button>(true))
            if (b.name == n) return b;
        return null;
    }

    GameObject MakeAndRegister(string n)
    {
        var go = new GameObject(n);
        Reg(go, n); return go;
    }

    GameObject MakeChild(string n, Transform parent)
    {
        var go = new GameObject(n);
        Reg(go, n);
        go.transform.SetParent(parent, false);
        go.AddComponent<RectTransform>();
        return go;
    }

    GameObject Stretch(GameObject go)
    {
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
        return go;
    }

    GameObject Place(GameObject go,
        Vector2 aMin, Vector2 aMax, Vector2 pivot, Vector2 pos, Vector2 size)
    {
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = aMin; rt.anchorMax = aMax; rt.pivot = pivot;
        rt.anchoredPosition = pos; rt.sizeDelta = size;
        return go;
    }

    Text AddText(GameObject go,
        Vector2 aMin, Vector2 aMax, Vector2 pivot, Vector2 pos, Vector2 size)
    {
        Place(go, aMin, aMax, pivot, pos, size);
        Text t = go.AddComponent<Text>();
        t.font      = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.alignment = TextAnchor.MiddleCenter;
        return t;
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
