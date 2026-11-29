using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class GameSettings
{
    public static readonly int[] FpsOptions = { 30, 60, 120, 144, 240, 0 };

    public static readonly string[] KeyFields =
    {
        "leftKey", "rightKey", "jumpKey", "downKey", "dashKey", "shadowStepKey", "lockInKey",
        "attackKey", "zoomKey", "inventoryKey", "dropKey", "saveButton", "loadButton"
    };

    const string KMaster = "set_master";
    const string KMusic = "set_music";
    const string KSfx = "set_sfx";
    const string KMusicMute = "set_music_mute";
    const string KSfxMute = "set_sfx_mute";
    const string KFull = "set_full";
    const string KW = "set_res_w";
    const string KH = "set_res_h";
    const string KFps = "set_fps";
    const string KShowFps = "set_showfps";

    static readonly Keybinds fallbackKeys = new Keybinds();
    static Keybinds appliedTo;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
        ApplyAudio();
        ApplyDisplay();
        ApplyFps();
        ApplyKeybinds();
        FpsCounter.SetVisible(PlayerPrefs.GetInt(KShowFps, 0) == 1);
        SettingsMenu.TryBuild(SceneManager.GetActiveScene());
    }

    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ApplyAudio();
        ApplyKeybinds();
        SettingsMenu.TryBuild(scene);
    }

    public static void ApplyAudio()
    {
        if (PlayerPrefs.HasKey(KMaster)) AudioListener.volume = PlayerPrefs.GetFloat(KMaster, 1f);
        var am = AudioManager.Instance;
        if (am == null) return;
        if (am.musicSource != null)
        {
            if (PlayerPrefs.HasKey(KMusic)) am.musicSource.volume = PlayerPrefs.GetFloat(KMusic, 1f);
            if (PlayerPrefs.HasKey(KMusicMute)) am.musicSource.mute = PlayerPrefs.GetInt(KMusicMute, 0) == 1;
        }
        if (am.sfxSource != null)
        {
            if (PlayerPrefs.HasKey(KSfx)) am.sfxSource.volume = PlayerPrefs.GetFloat(KSfx, 1f);
            if (PlayerPrefs.HasKey(KSfxMute)) am.sfxSource.mute = PlayerPrefs.GetInt(KSfxMute, 0) == 1;
        }
    }

    public static void ApplyDisplay()
    {
        if (!PlayerPrefs.HasKey(KW) || !PlayerPrefs.HasKey(KH)) return;
        bool full = PlayerPrefs.GetInt(KFull, 1) == 1;
        Screen.SetResolution(PlayerPrefs.GetInt(KW), PlayerPrefs.GetInt(KH), full ? FullScreenMode.ExclusiveFullScreen : FullScreenMode.Windowed);
    }

    public static void ApplyFps()
    {
        if (PlayerPrefs.HasKey(KFps)) ApplyFpsValue(PlayerPrefs.GetInt(KFps));
    }

    static void ApplyFpsValue(int fps)
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = fps > 0 ? fps : -1;
    }

    public static void ApplyKeybinds()
    {
        var pd = PlayerData.Instance;
        if (pd == null || pd.keybinds == null) return;
        var kb = pd.keybinds;
        if (ReferenceEquals(kb, appliedTo)) return;
        appliedTo = kb;
        for (int i = 0; i < KeyFields.Length; i++)
        {
            string key = "kb_" + KeyFields[i];
            if (PlayerPrefs.HasKey(key)) Field(KeyFields[i]).SetValue(kb, (KeyCode)PlayerPrefs.GetInt(key));
        }
    }

    public static void SetMaster(float v)
    {
        AudioListener.volume = v;
        PlayerPrefs.SetFloat(KMaster, v);
    }

    public static float Master
    {
        get { return AudioListener.volume; }
    }

    public static float Music
    {
        get
        {
            var am = AudioManager.Instance;
            if (am != null && am.musicSource != null) return am.musicSource.volume;
            return PlayerPrefs.GetFloat(KMusic, 1f);
        }
    }

    public static void SetMusic(float v)
    {
        PlayerPrefs.SetFloat(KMusic, v);
        var am = AudioManager.Instance;
        if (am != null && am.musicSource != null) am.musicSource.volume = v;
    }

    public static bool MusicMuted
    {
        get
        {
            var am = AudioManager.Instance;
            if (am != null && am.musicSource != null) return am.musicSource.mute;
            return PlayerPrefs.GetInt(KMusicMute, 0) == 1;
        }
    }

    public static void SetMusicMuted(bool m)
    {
        PlayerPrefs.SetInt(KMusicMute, m ? 1 : 0);
        var am = AudioManager.Instance;
        if (am != null && am.musicSource != null) am.musicSource.mute = m;
    }

    public static float Sfx
    {
        get
        {
            var am = AudioManager.Instance;
            if (am != null && am.sfxSource != null) return am.sfxSource.volume;
            return PlayerPrefs.GetFloat(KSfx, 1f);
        }
    }

    public static void SetSfx(float v)
    {
        PlayerPrefs.SetFloat(KSfx, v);
        var am = AudioManager.Instance;
        if (am != null && am.sfxSource != null) am.sfxSource.volume = v;
    }

    public static bool SfxMuted
    {
        get
        {
            var am = AudioManager.Instance;
            if (am != null && am.sfxSource != null) return am.sfxSource.mute;
            return PlayerPrefs.GetInt(KSfxMute, 0) == 1;
        }
    }

    public static void SetSfxMuted(bool m)
    {
        PlayerPrefs.SetInt(KSfxMute, m ? 1 : 0);
        var am = AudioManager.Instance;
        if (am != null && am.sfxSource != null) am.sfxSource.mute = m;
    }

    public static List<Vector2Int> Resolutions()
    {
        var list = new List<Vector2Int>();
        var all = Screen.resolutions;
        for (int i = 0; i < all.Length; i++)
        {
            var r = all[i];
            if (r.height <= 0) continue;
            if (Mathf.Abs(r.width / (float)r.height - 16f / 9f) > 0.02f) continue;
            var v = new Vector2Int(r.width, r.height);
            if (!list.Contains(v)) list.Add(v);
        }
        if (list.Count == 0)
        {
            list.Add(new Vector2Int(1280, 720));
            list.Add(new Vector2Int(1600, 900));
            list.Add(new Vector2Int(1920, 1080));
        }
        list.Sort((a, b) => a.x.CompareTo(b.x));
        return list;
    }

    public static void SetDisplay(int w, int h, bool full)
    {
        PlayerPrefs.SetInt(KW, w);
        PlayerPrefs.SetInt(KH, h);
        PlayerPrefs.SetInt(KFull, full ? 1 : 0);
        Screen.SetResolution(w, h, full ? FullScreenMode.ExclusiveFullScreen : FullScreenMode.Windowed);
    }

    public static void SetFps(int fps)
    {
        PlayerPrefs.SetInt(KFps, fps);
        ApplyFpsValue(fps);
    }

    public static bool ShowFps
    {
        get { return PlayerPrefs.GetInt(KShowFps, 0) == 1; }
    }

    public static void SetShowFps(bool v)
    {
        PlayerPrefs.SetInt(KShowFps, v ? 1 : 0);
        FpsCounter.SetVisible(v);
    }

    static Keybinds ActiveKeys
    {
        get
        {
            var pd = PlayerData.Instance;
            if (pd != null && pd.keybinds != null) return pd.keybinds;
            return fallbackKeys;
        }
    }

    static FieldInfo Field(string name)
    {
        return typeof(Keybinds).GetField(name);
    }

    public static KeyCode GetKey(string field)
    {
        return (KeyCode)Field(field).GetValue(ActiveKeys);
    }

    static void PutKey(string field, KeyCode key)
    {
        Field(field).SetValue(ActiveKeys, key);
        PlayerPrefs.SetInt("kb_" + field, (int)key);
    }

    public static void AssignKey(string field, KeyCode key)
    {
        var old = GetKey(field);
        for (int i = 0; i < KeyFields.Length; i++)
        {
            string other = KeyFields[i];
            if (other != field && GetKey(other) == key) PutKey(other, old);
        }
        PutKey(field, key);
    }

    public static void ResetKeys()
    {
        var def = new Keybinds();
        var kb = ActiveKeys;
        for (int i = 0; i < KeyFields.Length; i++)
        {
            Field(KeyFields[i]).SetValue(kb, Field(KeyFields[i]).GetValue(def));
            PlayerPrefs.DeleteKey("kb_" + KeyFields[i]);
        }
    }

    public static void ResetAll()
    {
        SetMaster(1f);
        SetMusic(1f);
        SetSfx(1f);
        SetMusicMuted(false);
        SetSfxMuted(false);
        var res = Resolutions();
        var best = res[res.Count - 1];
        SetDisplay(best.x, best.y, true);
        SetFps(60);
        SetShowFps(false);
        ResetKeys();
    }
}

public class FpsCounter : MonoBehaviour
{
    public static FpsCounter Instance { get; private set; }

    TextMeshProUGUI label;
    float acc;
    int frames;

    public static void SetVisible(bool visible)
    {
        if (visible && Instance == null)
        {
            var go = new GameObject("FpsCounter", typeof(RectTransform));
            DontDestroyOnLoad(go);
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 1000;
            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            go.AddComponent<FpsCounter>();
        }
        else if (!visible && Instance != null)
        {
            Destroy(Instance.gameObject);
        }
    }

    void Awake()
    {
        Instance = this;
        var go = new GameObject("Text", typeof(RectTransform));
        go.transform.SetParent(transform, false);
        label = go.AddComponent<TextMeshProUGUI>();
        label.fontSize = 34f;
        label.color = Color.white;
        label.raycastTarget = false;
        label.alignment = TextAlignmentOptions.TopLeft;
        label.text = "-- FPS";
        var rt = label.rectTransform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 1f);
        rt.anchoredPosition = new Vector2(16f, -12f);
        rt.sizeDelta = new Vector2(300f, 50f);
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    void Update()
    {
        acc += Time.unscaledDeltaTime;
        frames++;
        if (acc >= 0.5f)
        {
            label.text = Mathf.RoundToInt(frames / acc) + " FPS";
            acc = 0f;
            frames = 0;
        }
    }
}

public class SettingsMenu : MonoBehaviour
{
    static SettingsMenu instance;
    static KeyCode[] allKeys;

    static readonly Color BgDark = new Color32(5, 9, 16, 255);
    static readonly Color GridCol = new Color32(0, 229, 255, 14);
    static readonly Color PanelFill = new Color32(10, 17, 28, 245);
    static readonly Color TrackFill = new Color32(16, 28, 42, 255);
    static readonly Color Cyan = new Color32(0, 229, 255, 255);
    static readonly Color CyanDim = new Color32(0, 120, 140, 255);
    static readonly Color TextCol = new Color32(200, 235, 245, 255);
    static readonly Color DimText = new Color32(100, 135, 150, 255);
    static readonly Color BtnFill = new Color32(14, 26, 40, 255);
    static readonly Color BtnHover = new Color32(0, 60, 75, 255);
    static readonly Color BtnPress = new Color32(0, 95, 115, 255);
    static readonly Color TabOn = new Color32(0, 75, 92, 255);
    static readonly Color Warn = new Color32(255, 90, 110, 255);
    static readonly Vector2 TL = new Vector2(0f, 1f);
    static readonly Vector2 Mid = new Vector2(0.5f, 0.5f);

    static readonly string[] BindLabels =
    {
        "Move Left", "Move Right", "Jump", "Down", "Dash", "Shadow Step", "Lock In",
        "Attack", "Zoom Out", "Inventory", "Drop Item", "Quick Save", "Quick Load"
    };

    RectTransform root;
    RectTransform[] pages;
    Button[] tabs;
    TextMeshProUGUI[] tabTexts;
    Image promptRoot;
    TextMeshProUGUI promptText;
    readonly List<Action> refreshers = new List<Action>();
    List<Vector2Int> resList;
    int resIndex;
    int fpsIndex;
    bool fullscreen;
    int rebindIndex = -1;
    int rebindFrame;

    public static void TryBuild(Scene scene)
    {
        if (scene.name != "Settings" || instance != null) return;

        var roots = scene.GetRootGameObjects();
        for (int i = 0; i < roots.Length; i++)
        {
            if (roots[i].GetComponentInChildren<Canvas>(true) != null) Destroy(roots[i]);
        }

        var cam = Camera.main;
        if (cam != null)
        {
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = BgDark;
        }

        if (FindFirstObjectByType<EventSystem>() == null)
        {
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        }

        var go = new GameObject("SettingsCanvas", typeof(RectTransform));
        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 0;
        var scaler = go.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
        go.AddComponent<GraphicRaycaster>();
        go.AddComponent<SettingsMenu>();
    }

    static RectTransform NewRect(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return (RectTransform)go.transform;
    }

    static Image NewImage(string name, Transform parent, Color color)
    {
        var rt = NewRect(name, parent);
        var im = rt.gameObject.AddComponent<Image>();
        im.color = color;
        return im;
    }

    static TextMeshProUGUI NewText(Transform parent, string text, float size, Color color, TextAlignmentOptions align)
    {
        var rt = NewRect("Text", parent);
        var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
        t.text = text;
        t.fontSize = size;
        t.color = color;
        t.alignment = align;
        t.raycastTarget = false;
        t.characterSpacing = 3f;
        return t;
    }

    static void Stretch(RectTransform rt, float l, float t, float r, float b)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(l, b);
        rt.offsetMax = new Vector2(-r, -t);
    }

    static void Place(RectTransform rt, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size)
    {
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = pivot;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
    }

    static RectTransform Box(Transform parent, string name, float border, Color borderColor, Color fillColor)
    {
        var outer = NewImage(name, parent, borderColor);
        var fill = NewImage("Fill", outer.transform, fillColor);
        Stretch(fill.rectTransform, border, border, border, border);
        fill.raycastTarget = false;
        return outer.rectTransform;
    }

    static Button MakeButton(Transform parent, string label, Vector2 size, UnityAction onClick, out TextMeshProUGUI text)
    {
        var box = Box(parent, label, 2f, CyanDim, Color.white);
        box.sizeDelta = size;
        var fill = box.Find("Fill").GetComponent<Image>();
        var btn = box.gameObject.AddComponent<Button>();
        btn.targetGraphic = fill;
        var cb = btn.colors;
        cb.normalColor = BtnFill;
        cb.highlightedColor = BtnHover;
        cb.pressedColor = BtnPress;
        cb.selectedColor = BtnFill;
        cb.disabledColor = BtnFill;
        cb.colorMultiplier = 1f;
        cb.fadeDuration = 0.05f;
        btn.colors = cb;
        var nav = btn.navigation;
        nav.mode = Navigation.Mode.None;
        btn.navigation = nav;
        text = NewText(box, label, size.y * 0.42f, TextCol, TextAlignmentOptions.Center);
        Stretch(text.rectTransform, 6f, 0f, 6f, 0f);
        btn.onClick.AddListener(onClick);
        return btn;
    }

    static Slider MakeSlider(Transform parent, Vector2 pos, Vector2 size)
    {
        var rt = NewRect("Slider", parent);
        Place(rt, TL, TL, pos, size);

        var bg = Box(rt, "Background", 2f, CyanDim, TrackFill);
        Stretch(bg, 0f, 0f, 0f, 0f);

        var fillArea = NewRect("Fill Area", rt);
        Stretch(fillArea, 6f, 6f, 6f, 6f);
        var fillImg = NewImage("Fill", fillArea, Cyan);
        fillImg.raycastTarget = false;
        var fillRt = fillImg.rectTransform;
        fillRt.anchorMin = Vector2.zero;
        fillRt.anchorMax = Vector2.one;
        fillRt.offsetMin = Vector2.zero;
        fillRt.offsetMax = Vector2.zero;

        var handleArea = NewRect("Handle Slide Area", rt);
        Stretch(handleArea, 8f, 0f, 8f, 0f);
        var handleImg = NewImage("Handle", handleArea, Cyan);
        var handle = handleImg.rectTransform;
        handle.anchorMin = new Vector2(0f, 0f);
        handle.anchorMax = new Vector2(0f, 1f);
        handle.pivot = Mid;
        handle.sizeDelta = new Vector2(16f, 16f);
        handle.anchoredPosition = Vector2.zero;

        var slider = rt.gameObject.AddComponent<Slider>();
        slider.fillRect = fillRt;
        slider.handleRect = handle;
        slider.targetGraphic = handleImg;
        slider.direction = Slider.Direction.LeftToRight;
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.wholeNumbers = false;
        slider.transition = Selectable.Transition.None;
        var nav = slider.navigation;
        nav.mode = Navigation.Mode.None;
        slider.navigation = nav;
        return slider;
    }

    static string Pretty(KeyCode k)
    {
        switch (k)
        {
            case KeyCode.Mouse0: return "Left Mouse";
            case KeyCode.Mouse1: return "Right Mouse";
            case KeyCode.Mouse2: return "Middle Mouse";
        }
        string s = k.ToString();
        if (s.StartsWith("Alpha")) return s.Substring(5);
        if (s.StartsWith("Keypad")) return "Num " + s.Substring(6);
        var sb = new StringBuilder();
        for (int i = 0; i < s.Length; i++)
        {
            if (i > 0 && char.IsUpper(s[i]) && !char.IsUpper(s[i - 1])) sb.Append(' ');
            sb.Append(s[i]);
        }
        return sb.ToString();
    }

    void Awake()
    {
        instance = this;
        root = (RectTransform)transform;

        if (allKeys == null)
        {
            var list = new List<KeyCode>();
            foreach (KeyCode k in Enum.GetValues(typeof(KeyCode)))
            {
                if (k == KeyCode.None || k == KeyCode.Escape) continue;
                if (k.ToString().StartsWith("Joystick")) continue;
                list.Add(k);
            }
            allKeys = list.ToArray();
        }

        resList = GameSettings.Resolutions();
        resIndex = 0;
        int bestDiff = int.MaxValue;
        for (int i = 0; i < resList.Count; i++)
        {
            int diff = Mathf.Abs(resList[i].x - Screen.width);
            if (diff < bestDiff)
            {
                bestDiff = diff;
                resIndex = i;
            }
        }
        fullscreen = Screen.fullScreen;
        fpsIndex = Array.IndexOf(GameSettings.FpsOptions, Application.targetFrameRate);
        if (fpsIndex < 0) fpsIndex = GameSettings.FpsOptions.Length - 1;

        var bg = NewImage("Background", root, BgDark);
        Stretch(bg.rectTransform, 0f, 0f, 0f, 0f);
        bg.raycastTarget = false;

        for (int x = -1536; x <= 1536; x += 96)
        {
            var v = NewImage("GridV", root, GridCol);
            Place(v.rectTransform, Mid, Mid, new Vector2(x, 0f), new Vector2(2f, 2400f));
            v.raycastTarget = false;
        }
        for (int y = -576; y <= 576; y += 96)
        {
            var h = NewImage("GridH", root, GridCol);
            Place(h.rectTransform, Mid, Mid, new Vector2(0f, y), new Vector2(4000f, 2f));
            h.raycastTarget = false;
        }

        var tag = NewText(root, "ZEALOT // SYSTEM CONFIG", 28f, DimText, TextAlignmentOptions.Left);
        tag.characterSpacing = 6f;
        Place(tag.rectTransform, TL, TL, new Vector2(40f, -30f), new Vector2(900f, 40f));

        var panel = Box(root, "Panel", 3f, CyanDim, PanelFill);
        Place(panel, Mid, Mid, Vector2.zero, new Vector2(1500f, 900f));
        AddCorners(panel);

        var title = NewText(panel, "SETTINGS", 72f, Cyan, TextAlignmentOptions.Center);
        title.fontStyle = FontStyles.Bold;
        title.characterSpacing = 14f;
        Place(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -24f), new Vector2(900f, 90f));

        var titleLine = NewImage("TitleLine", panel, CyanDim);
        titleLine.raycastTarget = false;
        Place(titleLine.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -122f), new Vector2(1380f, 2f));

        string[] tabNames = { "AUDIO", "VIDEO", "CONTROLS" };
        tabs = new Button[tabNames.Length];
        tabTexts = new TextMeshProUGUI[tabNames.Length];
        pages = new RectTransform[tabNames.Length];
        for (int i = 0; i < tabNames.Length; i++)
        {
            int idx = i;
            TextMeshProUGUI tt;
            tabs[i] = MakeButton(panel, tabNames[i], new Vector2(300f, 64f), () => ShowPage(idx), out tt);
            tabTexts[i] = tt;
            Place((RectTransform)tabs[i].transform, TL, TL, new Vector2(280f + i * 320f, -146f), new Vector2(300f, 64f));

            var page = NewRect("Page" + i, panel);
            Stretch(page, 60f, 232f, 60f, 130f);
            pages[i] = page;
        }

        TextMeshProUGUI rt1;
        var reset = MakeButton(panel, "RESET TO DEFAULTS", new Vector2(460f, 70f), OnReset, out rt1);
        Place((RectTransform)reset.transform, Vector2.zero, Vector2.zero, new Vector2(60f, 40f), new Vector2(460f, 70f));

        TextMeshProUGUI rt2;
        var back = MakeButton(panel, "BACK", new Vector2(300f, 70f), OnBack, out rt2);
        Place((RectTransform)back.transform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-60f, 40f), new Vector2(300f, 70f));

        BuildAudio(pages[0]);
        BuildVideo(pages[1]);
        BuildControls(pages[2]);

        promptRoot = NewImage("Prompt", root, new Color(0f, 0f, 0f, 0.78f));
        Stretch(promptRoot.rectTransform, 0f, 0f, 0f, 0f);
        var pbox = Box(promptRoot.transform, "Box", 3f, Cyan, PanelFill);
        Place(pbox, Mid, Mid, Vector2.zero, new Vector2(900f, 360f));
        promptText = NewText(pbox, "", 52f, Cyan, TextAlignmentOptions.Center);
        Stretch(promptText.rectTransform, 20f, 20f, 20f, 20f);
        promptRoot.gameObject.SetActive(false);

        ShowPage(0);
        RefreshAll();
    }

    void AddCorners(RectTransform panel)
    {
        for (int cx = 0; cx < 2; cx++)
        {
            for (int cy = 0; cy < 2; cy++)
            {
                var anchor = new Vector2(cx, cy);
                var h = NewImage("CornerH", panel, Cyan);
                h.raycastTarget = false;
                Place(h.rectTransform, anchor, anchor, Vector2.zero, new Vector2(60f, 6f));
                var v = NewImage("CornerV", panel, Cyan);
                v.raycastTarget = false;
                Place(v.rectTransform, anchor, anchor, Vector2.zero, new Vector2(6f, 60f));
            }
        }
    }

    void OnDestroy()
    {
        if (instance == this) instance = null;
        PlayerPrefs.Save();
    }

    void ShowPage(int idx)
    {
        for (int i = 0; i < pages.Length; i++)
        {
            bool on = i == idx;
            pages[i].gameObject.SetActive(on);
            var cb = tabs[i].colors;
            cb.normalColor = on ? TabOn : BtnFill;
            cb.selectedColor = cb.normalColor;
            tabs[i].colors = cb;
            tabTexts[i].color = on ? Cyan : DimText;
        }
    }

    void RefreshAll()
    {
        for (int i = 0; i < refreshers.Count; i++) refreshers[i]();
    }

    TextMeshProUGUI Label(RectTransform page, string text, float y)
    {
        var t = NewText(page, text, 38f, TextCol, TextAlignmentOptions.Left);
        Place(t.rectTransform, TL, TL, new Vector2(0f, y), new Vector2(380f, 64f));
        return t;
    }

    void AddSliderRow(RectTransform page, string label, float y, Func<float> get, Action<float> set, Func<bool> getMute, Action<bool> setMute)
    {
        Label(page, label, y);
        var slider = MakeSlider(page, new Vector2(400f, y - 12f), new Vector2(560f, 40f));
        var pct = NewText(page, "100%", 36f, Cyan, TextAlignmentOptions.Center);
        Place(pct.rectTransform, TL, TL, new Vector2(980f, y), new Vector2(120f, 64f));
        slider.onValueChanged.AddListener(v =>
        {
            set(v);
            pct.text = Mathf.RoundToInt(v * 100f) + "%";
        });

        TextMeshProUGUI muteText = null;
        if (getMute != null)
        {
            var btn = MakeButton(page, "MUTE", new Vector2(220f, 64f), () =>
            {
                setMute(!getMute());
                RefreshAll();
            }, out muteText);
            Place((RectTransform)btn.transform, TL, TL, new Vector2(1130f, y), new Vector2(220f, 64f));
        }

        refreshers.Add(() =>
        {
            float v = get();
            slider.SetValueWithoutNotify(v);
            pct.text = Mathf.RoundToInt(v * 100f) + "%";
            if (muteText != null)
            {
                bool m = getMute();
                muteText.text = m ? "MUTED" : "MUTE";
                muteText.color = m ? Warn : TextCol;
            }
        });
    }

    void AddToggleRow(RectTransform page, string label, float y, Func<bool> get, Action<bool> set)
    {
        Label(page, label, y);
        TextMeshProUGUI txt;
        var b = MakeButton(page, "OFF", new Vector2(300f, 64f), () =>
        {
            set(!get());
            RefreshAll();
        }, out txt);
        Place((RectTransform)b.transform, TL, TL, new Vector2(400f, y), new Vector2(300f, 64f));
        refreshers.Add(() =>
        {
            bool on = get();
            txt.text = on ? "ON" : "OFF";
            txt.color = on ? Cyan : DimText;
        });
    }

    void AddStepperRow(RectTransform page, string label, float y, Func<string> text, Action<int> step)
    {
        Label(page, label, y);
        TextMeshProUGUI lt;
        var left = MakeButton(page, "<", new Vector2(64f, 64f), () =>
        {
            step(-1);
            RefreshAll();
        }, out lt);
        Place((RectTransform)left.transform, TL, TL, new Vector2(400f, y), new Vector2(64f, 64f));

        var val = NewText(page, "", 38f, Cyan, TextAlignmentOptions.Center);
        Place(val.rectTransform, TL, TL, new Vector2(470f, y), new Vector2(360f, 64f));

        TextMeshProUGUI rtx;
        var right = MakeButton(page, ">", new Vector2(64f, 64f), () =>
        {
            step(1);
            RefreshAll();
        }, out rtx);
        Place((RectTransform)right.transform, TL, TL, new Vector2(836f, y), new Vector2(64f, 64f));

        refreshers.Add(() => val.text = text());
    }

    void BuildAudio(RectTransform page)
    {
        AddSliderRow(page, "Master", 0f, () => GameSettings.Master, GameSettings.SetMaster, null, null);
        AddSliderRow(page, "Music", -100f, () => GameSettings.Music, GameSettings.SetMusic, () => GameSettings.MusicMuted, GameSettings.SetMusicMuted);
        AddSliderRow(page, "SFX", -200f, () => GameSettings.Sfx, GameSettings.SetSfx, () => GameSettings.SfxMuted, GameSettings.SetSfxMuted);
    }

    void ApplyDisplayState()
    {
        GameSettings.SetDisplay(resList[resIndex].x, resList[resIndex].y, fullscreen);
    }

    void BuildVideo(RectTransform page)
    {
        AddToggleRow(page, "Fullscreen", 0f, () => fullscreen, v =>
        {
            fullscreen = v;
            ApplyDisplayState();
        });

        AddStepperRow(page, "Resolution", -100f,
            () => resList[resIndex].x + " x " + resList[resIndex].y,
            d =>
            {
                resIndex = Mathf.Clamp(resIndex + d, 0, resList.Count - 1);
                ApplyDisplayState();
            });

        AddStepperRow(page, "FPS Limit", -200f,
            () => GameSettings.FpsOptions[fpsIndex] > 0 ? GameSettings.FpsOptions[fpsIndex].ToString() : "UNLIMITED",
            d =>
            {
                fpsIndex = Mathf.Clamp(fpsIndex + d, 0, GameSettings.FpsOptions.Length - 1);
                GameSettings.SetFps(GameSettings.FpsOptions[fpsIndex]);
            });

        AddToggleRow(page, "Show FPS", -300f, () => GameSettings.ShowFps, GameSettings.SetShowFps);
    }

    void BuildControls(RectTransform page)
    {
        for (int i = 0; i < GameSettings.KeyFields.Length; i++)
        {
            int idx = i;
            int col = i < 7 ? 0 : 1;
            int row = i < 7 ? i : i - 7;
            float x = col * 700f;
            float y = -row * 72f;

            var lab = NewText(page, BindLabels[i], 32f, TextCol, TextAlignmentOptions.Left);
            Place(lab.rectTransform, TL, TL, new Vector2(x, y), new Vector2(330f, 60f));

            TextMeshProUGUI kt;
            var b = MakeButton(page, "", new Vector2(300f, 60f), () => StartRebind(idx), out kt);
            kt.color = Cyan;
            Place((RectTransform)b.transform, TL, TL, new Vector2(x + 340f, y), new Vector2(300f, 60f));
            refreshers.Add(() => kt.text = Pretty(GameSettings.GetKey(GameSettings.KeyFields[idx])));
        }

        var note = NewText(page, "FIXED:   1-5 / MOUSE WHEEL = HOTBAR     ESC = PAUSE / CLOSE", 26f, DimText, TextAlignmentOptions.Left);
        Place(note.rectTransform, TL, TL, new Vector2(0f, -495f), new Vector2(1380f, 40f));
    }

    void StartRebind(int index)
    {
        rebindIndex = index;
        rebindFrame = Time.frameCount;
        promptText.text = "PRESS A KEY FOR\n" + BindLabels[index].ToUpper() + "\n\nESC TO CANCEL";
        promptRoot.gameObject.SetActive(true);
    }

    void EndRebind()
    {
        rebindIndex = -1;
        promptRoot.gameObject.SetActive(false);
        RefreshAll();
    }

    void OnReset()
    {
        GameSettings.ResetAll();
        fullscreen = true;
        resIndex = resList.Count - 1;
        fpsIndex = Array.IndexOf(GameSettings.FpsOptions, 60);
        RefreshAll();
    }

    void OnBack()
    {
        PlayerPrefs.Save();
        SceneManager.LoadScene("MainMenu");
    }

    void Update()
    {
        if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }

        if (rebindIndex >= 0)
        {
            if (Time.frameCount == rebindFrame) return;
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                EndRebind();
                return;
            }
            for (int i = 0; i < allKeys.Length; i++)
            {
                if (Input.GetKeyDown(allKeys[i]))
                {
                    GameSettings.AssignKey(GameSettings.KeyFields[rebindIndex], allKeys[i]);
                    EndRebind();
                    return;
                }
            }
            return;
        }

        if (Input.GetKeyDown(KeyCode.Escape)) OnBack();
    }
}