using System.Reflection;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SkillCooldownUI : MonoBehaviour
{
    private const string GameScene = "MainArea";
    private const float SlotSize = 80f;
    private const float Gap = 10f;
    private const float MarginBottom = 30f;

    public static SkillCooldownUI Instance { get; private set; }

    private static readonly Color BgColor = new Color(0.08f, 0.08f, 0.1f, 0.96f);
    private static readonly Color BorderNotReady = new Color(0.32f, 0.32f, 0.37f, 1f);
    private static readonly Color BorderLocked = new Color(0.18f, 0.18f, 0.21f, 0.8f);
    private static readonly Color OverlayColor = new Color(0f, 0f, 0f, 0.68f);

    private static readonly Color DashAccent = new Color(0.25f, 0.85f, 1f, 1f);
    private static readonly Color DoubleJumpAccent = new Color(0.35f, 0.95f, 0.45f, 1f);
    private static readonly Color LightFootedAccent = new Color(0.76f, 0.32f, 1f, 1f);
    private static readonly Color LockInAccent = new Color(1f, 0.72f, 0.2f, 1f);
    private static readonly Color ShadowAccent = new Color(0.66f, 0.67f, 0.71f, 1f);
    private static readonly Color ShadowActiveAccent = new Color(0.84f, 0.85f, 0.90f, 1f);

    private static Font uiFont;
    private static Sprite whiteSprite;

    private class SkillSlotView
    {
        public Image border;
        public Image icon;
        public Image overlay;
        public Text centerText;
        public Text countText;
        public Text keyText;
        public Color accent;
    }

    private SkillSlotView dashSlot;
    private SkillSlotView doubleJumpSlot;
    private SkillSlotView lightFootedSlot;
    private SkillSlotView lockInSlot;
    private SkillSlotView shadowSlot;

    private PlayerDoubleJump playerDoubleJump;
    private PlayerLockIn playerLockIn;
    private PlayerShadowStep playerShadowStep;

    private FieldInfo doubleJumpField;
    private FieldInfo lockInTimeField;
    private FieldInfo shadowHasCloneField;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Hook()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
        Build(SceneManager.GetActiveScene());
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Build(scene);
    }

    private static void Build(Scene scene)
    {
        if (scene.name != GameScene || Instance != null) return;

        var canvasGo = new GameObject("SkillsCanvas", typeof(RectTransform));
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = -2;

        var scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        canvasGo.AddComponent<SkillCooldownUI>();
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (whiteSprite == null) whiteSprite = CreateWhiteSprite();

        doubleJumpField = typeof(PlayerDoubleJump).GetField(
            "currentDoubleJumps",
            BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public
        );
        lockInTimeField = typeof(PlayerLockIn).GetField(
            "lastLockIn",
            BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public
        );
        shadowHasCloneField = typeof(PlayerShadowStep).GetField(
            "hasClone",
            BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public
        );

        BuildHierarchy();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void BuildHierarchy()
    {
        const int slotCount = 5;

        var barGo = new GameObject("SkillsBar", typeof(RectTransform));
        barGo.transform.SetParent(transform, false);

        var bar = (RectTransform)barGo.transform;
        bar.anchorMin = bar.anchorMax = bar.pivot = new Vector2(0.5f, 0f);
        bar.anchoredPosition = new Vector2(0f, MarginBottom);
        bar.sizeDelta = new Vector2(slotCount * SlotSize + (slotCount - 1) * Gap, SlotSize);

        dashSlot = CreateSlot(bar, 0, "DASH", DashAccent, CreatePixelSprite(DashPattern), Image.FillMethod.Radial360);
        doubleJumpSlot = CreateSlot(bar, 1, "2x JUMP", DoubleJumpAccent, CreatePixelSprite(DoubleJumpPattern), Image.FillMethod.Radial360);
        lightFootedSlot = CreateSlot(bar, 2, "GLIDE", LightFootedAccent, CreatePixelSprite(LightFootedPattern), Image.FillMethod.Vertical);
        lockInSlot = CreateSlot(bar, 3, "LOCK IN", LockInAccent, CreatePixelSprite(LockInPattern), Image.FillMethod.Radial360);
        shadowSlot = CreateSlot(bar, 4, "SHADOW", ShadowAccent, CreatePixelSprite(ShadowPattern), Image.FillMethod.Radial360);
    }

    private SkillSlotView CreateSlot(
        Transform parent,
        int index,
        string label,
        Color accent,
        Sprite iconSprite,
        Image.FillMethod fillMethod)
    {
        var go = new GameObject("SkillSlot_" + label, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);

        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 0.5f);
        rt.sizeDelta = new Vector2(SlotSize, SlotSize);
        rt.anchoredPosition = new Vector2(index * (SlotSize + Gap), 0f);

        var border = go.GetComponent<Image>();
        border.color = accent;
        border.raycastTarget = false;

        var bgGo = new GameObject("Bg", typeof(RectTransform), typeof(Image));
        bgGo.transform.SetParent(go.transform, false);
        Stretch((RectTransform)bgGo.transform, 3f);
        var bg = bgGo.GetComponent<Image>();
        bg.color = BgColor;
        bg.raycastTarget = false;

        var iconGo = new GameObject("Icon", typeof(RectTransform), typeof(Image));
        iconGo.transform.SetParent(go.transform, false);
        Stretch((RectTransform)iconGo.transform, 14f);
        var icon = iconGo.GetComponent<Image>();
        icon.sprite = iconSprite;
        icon.color = accent;
        icon.preserveAspect = true;
        icon.raycastTarget = false;

        var overlayGo = new GameObject("CooldownOverlay", typeof(RectTransform), typeof(Image));
        overlayGo.transform.SetParent(go.transform, false);
        Stretch((RectTransform)overlayGo.transform, 3f);
        var overlay = overlayGo.GetComponent<Image>();
        overlay.sprite = whiteSprite;
        overlay.color = OverlayColor;
        overlay.type = Image.Type.Filled;
        overlay.fillMethod = fillMethod;
        overlay.fillOrigin = fillMethod == Image.FillMethod.Vertical
            ? (int)Image.OriginVertical.Top
            : (int)Image.Origin360.Top;
        overlay.fillClockwise = false;
        overlay.fillAmount = 0f;
        overlay.raycastTarget = false;

        var centerText = NewText(go.transform, "CooldownText", 24, TextAnchor.MiddleCenter, Color.white, 4f);
        centerText.fontStyle = FontStyle.Bold;
        centerText.gameObject.AddComponent<Outline>().effectColor = Color.black;

        var countText = NewText(go.transform, "CountText", 20, TextAnchor.LowerRight, Color.white, 6f);
        countText.fontStyle = FontStyle.Bold;
        countText.gameObject.AddComponent<Outline>().effectColor = Color.black;

        var keyText = NewText(go.transform, "KeyText", 13, TextAnchor.UpperLeft, new Color(0.85f, 0.85f, 0.9f, 1f), 6f);
        keyText.gameObject.AddComponent<Outline>().effectColor = Color.black;

        var nameText = NewText(go.transform, "Label", 12, TextAnchor.UpperCenter, new Color(0.85f, 0.85f, 0.9f, 0.95f), 0f);
        var nameRt = (RectTransform)nameText.transform;
        nameRt.anchorMin = new Vector2(0f, 0f);
        nameRt.anchorMax = new Vector2(1f, 0f);
        nameRt.pivot = new Vector2(0.5f, 1f);
        nameRt.anchoredPosition = new Vector2(0f, -4f);
        nameRt.sizeDelta = new Vector2(0f, 18f);
        nameText.text = label;
        nameText.gameObject.AddComponent<Outline>().effectColor = Color.black;

        return new SkillSlotView
        {
            border = border,
            icon = icon,
            overlay = overlay,
            centerText = centerText,
            countText = countText,
            keyText = keyText,
            accent = accent
        };
    }

    private void Update()
    {
        var pd = PlayerData.Instance;
        if (pd == null) return;

        if (playerDoubleJump == null) playerDoubleJump = FindFirstObjectByType<PlayerDoubleJump>();
        if (playerLockIn == null) playerLockIn = FindFirstObjectByType<PlayerLockIn>();
        if (playerShadowStep == null) playerShadowStep = FindFirstObjectByType<PlayerShadowStep>();

        UpdateKeyLabels(pd);
        UpdateDash(pd);
        UpdateDoubleJump(pd);
        UpdateLightFooted(pd);
        UpdateLockIn(pd);
        UpdateShadowStep(pd);
    }

    private void UpdateKeyLabels(PlayerData pd)
    {
        if (pd.keybinds == null) return;
        dashSlot.keyText.text = ShortKey(pd.keybinds.dashKey);
        doubleJumpSlot.keyText.text = ShortKey(pd.keybinds.jumpKey);
        lightFootedSlot.keyText.text = ShortKey(pd.keybinds.jumpKey);
        lockInSlot.keyText.text = ShortKey(pd.keybinds.lockInKey);
        shadowSlot.keyText.text = ShortKey(pd.keybinds.shadowStepKey);
    }

    private void UpdateDash(PlayerData pd)
    {
        if (pd.dashData == null) return;
        var d = pd.dashData;

        bool hasCharge = d.dashCount > 0;
        bool recharging = d.dashCount < d.maxdashCount;
        float cd = Mathf.Max(0.01f, d.dashCooldown);
        float remaining = recharging ? Mathf.Max(0f, (d.lastDashTime + d.dashCooldown) - Time.time) : 0f;

        ApplyVisual(
            dashSlot,
            ready: hasCharge,
            locked: false,
            fillAmount: recharging ? Mathf.Clamp01(remaining / cd) : 0f,
            center: !hasCharge && remaining > 0f ? remaining.ToString("0.0") : "",
            count: d.maxdashCount > 1 ? d.dashCount.ToString() : ""
        );
    }

    private void UpdateDoubleJump(PlayerData pd)
    {
        if (pd.doubleJumpData == null) return;
        bool unlocked = pd.requiredSkills != null && pd.requiredSkills.Length > 1 && pd.requiredSkills[1];
        if (!unlocked)
        {
            ApplyVisual(doubleJumpSlot, false, true, 1f, "LOCK", "");
            return;
        }

        var dj = pd.doubleJumpData;
        int charges = dj.hasDoubleJump ? 1 : 0;
        if (playerDoubleJump != null && doubleJumpField != null)
        {
            charges = (int)doubleJumpField.GetValue(playerDoubleJump);
        }

        bool ready = dj.hasDoubleJump && charges > 0;
        float cd = Mathf.Max(0.01f, dj.doubleJumpCooldown);
        float remaining = !ready ? Mathf.Max(0f, (dj.lastDoubleJumpTime + dj.doubleJumpCooldown) - Time.time) : 0f;

        ApplyVisual(
            doubleJumpSlot,
            ready: ready,
            locked: false,
            fillAmount: ready ? 0f : (remaining > 0f ? Mathf.Clamp01(remaining / cd) : 1f),
            center: !ready && remaining > 0f ? remaining.ToString("0.0") : "",
            count: dj.doubleJumpCount > 1 ? charges.ToString() : ""
        );
    }

    private void UpdateLightFooted(PlayerData pd)
    {
        if (pd.lightFootedData == null) return;
        var lf = pd.lightFootedData;

        float max = Mathf.Max(0.01f, lf.maxLightFooted);
        float left = Mathf.Clamp((float)lf.lightFootedLeft, 0f, max);
        float ratio = left / max;
        bool ready = left > 1f;

        ApplyVisual(
            lightFootedSlot,
            ready: ready,
            locked: false,
            fillAmount: 1f - ratio,
            center: ratio < 0.99f ? left.ToString("0.0") : "",
            count: ""
        );
    }

    private void UpdateLockIn(PlayerData pd)
    {
        if (pd.lockInData == null) return;
        var li = pd.lockInData;

        if (li.secondChance <= 0f)
        {
            ApplyVisual(lockInSlot, false, true, 1f, "LOCK", "");
            return;
        }

        float lastLockIn = 0f;
        if (playerLockIn != null && lockInTimeField != null)
        {
            lastLockIn = (float)lockInTimeField.GetValue(playerLockIn);
        }

        float cd = Mathf.Max(0.01f, li.LockInCooldown);
        float remaining = Mathf.Max(0f, (lastLockIn + li.LockInCooldown) - Time.time);
        bool ready = remaining <= 0f;

        ApplyVisual(
            lockInSlot,
            ready: ready,
            locked: false,
            fillAmount: ready ? 0f : Mathf.Clamp01(remaining / cd),
            center: ready ? "" : remaining.ToString("0.0"),
            count: ""
        );
    }

    private void UpdateShadowStep(PlayerData pd)
    {
        if (pd.shadowStepData == null) return;
        bool unlocked = pd.requiredSkills != null && pd.requiredSkills.Length > 3 && pd.requiredSkills[3];
        if (!unlocked)
        {
            ApplyVisual(shadowSlot, false, true, 1f, "LOCK", "");
            return;
        }

        var ss = pd.shadowStepData;
        bool hasClone = false;
        if (playerShadowStep != null && shadowHasCloneField != null)
        {
            hasClone = (bool)shadowHasCloneField.GetValue(playerShadowStep);
        }

        if (hasClone)
        {
            float dur = Mathf.Max(0.01f, ss.SSduration);
            float activeRemaining = Mathf.Max(0f, (ss.lastSS + ss.SSduration) - Time.time);
            shadowSlot.border.color = ShadowActiveAccent;
            shadowSlot.icon.color = ShadowActiveAccent;
            shadowSlot.overlay.fillAmount = 1f - Mathf.Clamp01(activeRemaining / dur);
            shadowSlot.centerText.text = activeRemaining.ToString("0.0");
            shadowSlot.countText.text = "";
            return;
        }

        float cd = Mathf.Max(0.01f, ss.SScd);
        float cdRemaining = !ss.hasSS ? Mathf.Max(0f, (ss.lastSS + ss.SScd) - Time.time) : 0f;
        bool ready = ss.hasSS && cdRemaining <= 0f;

        ApplyVisual(
            shadowSlot,
            ready: ready,
            locked: false,
            fillAmount: ready ? 0f : Mathf.Clamp01(cdRemaining / cd),
            center: ready ? "" : cdRemaining.ToString("0.0"),
            count: ""
        );
    }

    private static void ApplyVisual(
        SkillSlotView slot,
        bool ready,
        bool locked,
        float fillAmount,
        string center,
        string count)
    {
        if (locked)
        {
            slot.border.color = BorderLocked;
            slot.icon.color = new Color(0.3f, 0.3f, 0.3f, 0.5f);
            slot.overlay.fillAmount = 1f;
            slot.centerText.text = center;
            slot.countText.text = "";
            return;
        }

        slot.border.color = ready ? slot.accent : BorderNotReady;
        slot.icon.color = ready ? slot.accent : new Color(slot.accent.r * 0.42f, slot.accent.g * 0.42f, slot.accent.b * 0.42f, 1f);
        slot.overlay.fillAmount = fillAmount;
        slot.centerText.text = center;
        slot.countText.text = count;
    }

    private static void Stretch(RectTransform rt, float inset)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(inset, inset);
        rt.offsetMax = new Vector2(-inset, -inset);
    }

    private static Text NewText(Transform parent, string name, int size, TextAnchor anchor, Color color, float inset)
    {
        if (uiFont == null)
        {
            uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (uiFont == null) uiFont = Font.CreateDynamicFontFromOSFont("Arial", 16);
        }

        var go = new GameObject(name, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        Stretch((RectTransform)go.transform, inset);

        var t = go.GetComponent<Text>();
        t.font = uiFont;
        t.fontSize = size;
        t.alignment = anchor;
        t.color = color;
        t.raycastTarget = false;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        return t;
    }

    private static string ShortKey(KeyCode key)
    {
        switch (key)
        {
            case KeyCode.LeftShift:
            case KeyCode.RightShift: return "SHIFT";
            case KeyCode.LeftControl:
            case KeyCode.RightControl: return "CTRL";
            case KeyCode.Space: return "SPACE";
            default: return key.ToString().ToUpper();
        }
    }

    private static Sprite CreateWhiteSprite()
    {
        var tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        tex.SetPixel(0, 0, Color.white);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f));
    }

    private static Sprite CreatePixelSprite(string[] rows)
    {
        int h = rows.Length;
        int w = rows[0].Length;
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Clamp
        };

        Color softWhiteTone = new Color(0.82f, 0.83f, 0.86f, 1f);
        Color greyTone = new Color(0.46f, 0.47f, 0.51f, 1f);
        Color blackTone = new Color(0.08f, 0.08f, 0.1f, 1f);

        for (int y = 0; y < h; y++)
        {
            string row = rows[h - 1 - y];
            for (int x = 0; x < w; x++)
            {
                char c = row[x];
                if (c == '#') tex.SetPixel(x, y, Color.white);
                else if (c == 'W') tex.SetPixel(x, y, softWhiteTone);
                else if (c == 'G') tex.SetPixel(x, y, greyTone);
                else if (c == 'B') tex.SetPixel(x, y, blackTone);
                else tex.SetPixel(x, y, Color.clear);
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 16f);
    }

    private static readonly string[] DashPattern =
    {
        "................",
        "................",
        ".....##...##....",
        "......##...##...",
        "..#####.#...##..",
        ".......###...##.",
        ".########.#...##",
        ".........###...#",
        ".........###...#",
        ".########.#...##",
        ".......###...##.",
        "..#####.#...##..",
        "......##...##...",
        ".....##...##....",
        "................",
        "................"
    };

    private static readonly string[] DoubleJumpPattern =
    {
        "................",
        ".......##.......",
        "......####......",
        ".....##..##.....",
        "....##....##....",
        "...##......##...",
        "................",
        ".......##.......",
        "......####......",
        ".....##..##.....",
        "....##....##....",
        "...##..##..##...",
        ".......##.......",
        ".......##.......",
        "......####......",
        "................"
    };

    private static readonly string[] LightFootedPattern =
    {
        "................",
        "...........####.",
        ".........######.",
        "........#######.",
        ".......###.###..",
        "......###.###...",
        ".....###.###....",
        "....###.###.....",
        "...###.###......",
        "...######.......",
        "..#####.........",
        "..###...........",
        ".##.............",
        ".#..............",
        "................",
        "................"
    };

    private static readonly string[] LockInPattern =
    {
        "................",
        ".......##.......",
        ".....######.....",
        "....##.##.##....",
        "...##..##..##...",
        "..##........##..",
        "..#....##....#..",
        ".####.####.####.",
        ".####.####.####.",
        "..#....##....#..",
        "..##........##..",
        "...##..##..##...",
        "....##.##.##....",
        ".....######.....",
        ".......##.......",
        "................"
    };

    private static readonly string[] ShadowPattern =
    {
        "................",
        "......BBBB......",
        ".....BWWWWB.....",
        "....BWBBBBWB....",
        "....BWWWWWWB....",
        ".....BWWWWB.....",
        "......BBBB......",
        "....BBWWWWBB....",
        "...BWWGGGGWWB...",
        "..BWWBGGGGBWWB..",
        "..BWB.GGGG.BWB..",
        "......BWWB......",
        ".....BWBBWB.....",
        "....BWB..BWB....",
        "..BBWB....BWBB..",
        "................"
    };
}