using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CoinUI : MonoBehaviour
{
    public const float PanelWidth = 140f;
    public const float PanelHeight = 80f;
    public const float MarginRight = 30f;
    public const float MarginBottom = 30f;

    private const string GameScene = "MainArea";
    private const float IconSize = 48f;
    private const float TextGap = 10f;

    public static CoinUI Instance { get; private set; }

    private static Font uiFont;

    private Text moneyText;
    private long lastMoney = long.MinValue;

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

        var canvasGo = new GameObject("CoinCanvas", typeof(RectTransform));
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = -2;

        var scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        canvasGo.AddComponent<CoinUI>();
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        BuildHierarchy();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void BuildHierarchy()
    {
        var rootGo = new GameObject("CoinRoot", typeof(RectTransform));
        rootGo.transform.SetParent(transform, false);

        var root = (RectTransform)rootGo.transform;
        root.anchorMin = root.anchorMax = root.pivot = new Vector2(1f, 0f);
        root.anchoredPosition = new Vector2(-MarginRight, MarginBottom);
        root.sizeDelta = new Vector2(PanelWidth, PanelHeight);

        var iconGo = new GameObject("Icon", typeof(RectTransform), typeof(Image));
        iconGo.transform.SetParent(rootGo.transform, false);
        var iconRt = (RectTransform)iconGo.transform;
        iconRt.anchorMin = iconRt.anchorMax = iconRt.pivot = new Vector2(1f, 0.5f);
        iconRt.sizeDelta = new Vector2(IconSize, IconSize);
        iconRt.anchoredPosition = Vector2.zero;
        var icon = iconGo.GetComponent<Image>();
        icon.sprite = CreateCoinSprite();
        icon.preserveAspect = true;
        icon.raycastTarget = false;

        if (uiFont == null)
        {
            uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (uiFont == null) uiFont = Font.CreateDynamicFontFromOSFont("Arial", 16);
        }

        var textGo = new GameObject("MoneyText", typeof(RectTransform), typeof(Text));
        textGo.transform.SetParent(rootGo.transform, false);
        var textRt = (RectTransform)textGo.transform;
        textRt.anchorMin = Vector2.zero;
        textRt.anchorMax = Vector2.one;
        textRt.offsetMin = Vector2.zero;
        textRt.offsetMax = new Vector2(-(IconSize + TextGap), 0f);

        moneyText = textGo.GetComponent<Text>();
        moneyText.font = uiFont;
        moneyText.fontSize = 34;
        moneyText.fontStyle = FontStyle.Bold;
        moneyText.alignment = TextAnchor.MiddleRight;
        moneyText.color = Color.white;
        moneyText.raycastTarget = false;
        moneyText.horizontalOverflow = HorizontalWrapMode.Overflow;
        moneyText.verticalOverflow = VerticalWrapMode.Overflow;
        textGo.AddComponent<Outline>().effectColor = Color.black;
        moneyText.text = "0";
    }

    private void Update()
    {
        var pd = PlayerData.Instance;
        if (pd == null || moneyText == null) return;
        if (pd.money == lastMoney) return;
        lastMoney = pd.money;
        moneyText.text = pd.money.ToString();
    }

    private static readonly string[] CoinPattern =
    {
        "....OOOO....",
        "..OOYYYYOO..",
        ".OYYLLYYYYO.",
        ".OYLYDDYYYO.",
        "OYLYYDDYYYYO",
        "OYLYYDDYYYYO",
        "OYYYYDDYYYYO",
        "OYYYYDDYYYYO",
        ".OYYYDDYYYO.",
        ".OYYYYYYYYO.",
        "..OOYYYYOO..",
        "....OOOO...."
    };

    private static Sprite CreateCoinSprite()
    {
        int h = CoinPattern.Length;
        int w = CoinPattern[0].Length;
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Clamp
        };

        Color outline = new Color(0.55f, 0.36f, 0f, 1f);
        Color fill = new Color(1f, 0.9f, 0.15f, 1f);
        Color light = new Color(1f, 1f, 0.65f, 1f);
        Color dark = new Color(0.86f, 0.64f, 0.05f, 1f);

        for (int y = 0; y < h; y++)
        {
            string row = CoinPattern[h - 1 - y];
            for (int x = 0; x < w; x++)
            {
                char c = row[x];
                if (c == 'O') tex.SetPixel(x, y, outline);
                else if (c == 'Y') tex.SetPixel(x, y, fill);
                else if (c == 'L') tex.SetPixel(x, y, light);
                else if (c == 'D') tex.SetPixel(x, y, dark);
                else tex.SetPixel(x, y, Color.clear);
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 16f);
    }
}