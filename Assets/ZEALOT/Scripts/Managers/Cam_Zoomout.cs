using UnityEngine;
using UnityEngine.InputSystem;

public class CameraZoom : MonoBehaviour
{
    public const int MoveSkillId = 22;
    public const int RangeSkillId = 23;
    const string ToggleKey = "set_zoom_toggle";
    static readonly float[] ZoomSizes = { 8f, 13f, 19f, 25f };

    public static bool Zooming { get; private set; }
    public static bool ToggleMode => PlayerPrefs.GetInt(ToggleKey, 0) == 1;

    public static void SetToggleMode(bool value)
    {
        PlayerPrefs.SetInt(ToggleKey, value ? 1 : 0);
    }

    public static bool InputBlocked
    {
        get
        {
            if (!Zooming) return false;
            return SkillLevel(MoveSkillId) <= 0;
        }
    }

    static int SkillLevel(int id)
    {
        var pd = PlayerData.Instance;
        if (pd == null || pd.skillLevels == null || id >= pd.skillLevels.Length) return 0;
        return pd.skillLevels[id];
    }

    [Range(0.01f, 0.2f)]
    public float zoomSpeed = 0.05f;

    Camera cam;
    float defaultSize;
    bool lastToggleMode;

    void Awake()
    {
        cam = Camera.main;
        if (cam == null) cam = GetComponent<Camera>();
        if (cam != null) defaultSize = cam.orthographicSize;
        Zooming = false;
        lastToggleMode = ToggleMode;
    }

    void OnDestroy()
    {
        Zooming = false;
    }

    bool KeyHeld()
    {
        if (PlayerData.Instance != null) return Input.GetKey(PlayerData.Instance.keybinds.zoomKey);
        return Keyboard.current != null && Keyboard.current.cKey.isPressed;
    }

    bool KeyDown()
    {
        if (PlayerData.Instance != null) return Input.GetKeyDown(PlayerData.Instance.keybinds.zoomKey);
        return Keyboard.current != null && Keyboard.current.cKey.wasPressedThisFrame;
    }

    void Update()
    {
        bool toggleMode = ToggleMode;
        if (toggleMode != lastToggleMode)
        {
            lastToggleMode = toggleMode;
            Zooming = false;
        }

        if (Time.timeScale == 0f) return;

        if (toggleMode)
        {
            if (KeyDown()) Zooming = !Zooming;
        }
        else
        {
            Zooming = KeyHeld();
        }
    }

    void LateUpdate()
    {
        if (cam == null) return;

        float target = defaultSize;
        if (Zooming)
        {
            int level = Mathf.Clamp(SkillLevel(RangeSkillId), 0, ZoomSizes.Length - 1);
            target = ZoomSizes[level];
        }

        cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, target, zoomSpeed);
    }
}