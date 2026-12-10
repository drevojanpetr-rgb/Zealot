using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class RunTimer : MonoBehaviour
{
    private const string GameScene = "MainArea";
    private const string BestKey = "ZEALOT_BestTime";
    private const float MarginRight = 30f;
    private const float MarginTop = 30f;

    private enum State { Waiting, Running, Finished }

    public static RunTimer Instance { get; private set; }

    private static Font uiFont;

    private Text bestText;
    private Text timeText;
    private State state = State.Waiting;
    private float elapsed;
    private float best = -1f;
    private Transform player;
    private Vector2 lastPos;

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

        var canvasGo = new GameObject("RunTimerCanvas", typeof(RectTransform));
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = -2;

        var scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        canvasGo.AddComponent<RunTimer>();
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (PlayerPrefs.HasKey(BestKey)) best = PlayerPrefs.GetFloat(BestKey);

        BuildHierarchy();
        Refresh();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void BuildHierarchy()
    {
        if (uiFont == null)
        {
            uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (uiFont == null) uiFont = Font.CreateDynamicFontFromOSFont("Arial", 16);
        }

        bestText = CreateText("BestText", 28, new Color(1f, 0.82f, 0.15f, 1f), 0f);
        timeText = CreateText("TimeText", 40, Color.white, -36f);
    }

    private Text CreateText(string name, int size, Color color, float y)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(transform, false);

        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(1f, 1f);
        rt.sizeDelta = new Vector2(500f, 48f);
        rt.anchoredPosition = new Vector2(-MarginRight, -MarginTop + y);

        var t = go.GetComponent<Text>();
        t.font = uiFont;
        t.fontSize = size;
        t.fontStyle = FontStyle.Bold;
        t.alignment = TextAnchor.UpperRight;
        t.color = color;
        t.raycastTarget = false;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        go.AddComponent<Outline>().effectColor = Color.black;
        return t;
    }

    private void Update()
    {
        var pd = PlayerData.Instance;

        if (player == null)
        {
            var go = GameObject.FindGameObjectWithTag("Player");
            if (go != null)
            {
                player = go.transform;
                lastPos = player.position;
            }
        }

        if (player != null && pd != null)
        {
            Vector2 pos = player.position;
            if (Vector2.Distance(lastPos, pos) > 2f && Vector2.Distance(pos, pd.savePoint) < 0.1f)
            {
                ResetRun();
            }
            lastPos = pos;
        }

        if (state == State.Waiting && pd != null && pd.keybinds != null && MoveKeyHeld(pd.keybinds))
        {
            state = State.Running;
        }

        if (state == State.Running) elapsed += Time.deltaTime;

        Refresh();
    }

    private static bool MoveKeyHeld(Keybinds k)
    {
        return Input.GetKey(k.leftKey)
            || Input.GetKey(k.rightKey)
            || Input.GetKey(k.downKey)
            || Input.GetKey(k.jumpKey)
            || Input.GetKey(k.dashKey);
    }

    public void ResetRun()
    {
        state = State.Waiting;
        elapsed = 0f;
    }

    public void Finish()
    {
        if (state != State.Running) return;
        state = State.Finished;

        if (best < 0f || elapsed < best)
        {
            best = elapsed;
            PlayerPrefs.SetFloat(BestKey, best);
            PlayerPrefs.Save();
        }
        Refresh();
    }

    private void Refresh()
    {
        if (bestText == null || timeText == null) return;
        bestText.text = "BEST  " + (best < 0f ? "--:--.--" : Format(best));
        timeText.text = Format(elapsed);
    }

    private static string Format(float t)
    {
        int cs = Mathf.Max(0, (int)(t * 100f));
        int m = cs / 6000;
        int s = (cs / 100) % 60;
        int c = cs % 100;
        return string.Format("{0:00}:{1:00}.{2:00}", m, s, c);
    }
}