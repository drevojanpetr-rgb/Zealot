using UnityEngine;
using UnityEngine.InputSystem;

public class CameraZoom : MonoBehaviour
{
    const string ToggleKey = "set_zoom_toggle";
    static readonly float[] ZoomSizes = { 8f, 13f, 19f, 25f };

    public static bool Zooming { get; private set; }
    public static bool ToggleMode => PlayerPrefs.GetInt(ToggleKey, 0) == 1;

    public static void SetToggleMode(bool value)
    {
        PlayerPrefs.SetInt(ToggleKey, value ? 1 : 0);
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

    bool CanZoomWhileMoving()
    {
        PlayerData pd = PlayerData.Instance;
        return pd != null && pd.zoomData != null && pd.zoomData.moveWhileZoom;
    }

    bool PlayerIsMoving()
    {
        PlayerStats ps = PlayerStats.Instance;
        if (ps == null) return false;

        if (!ps.isGrounded) return true;

        if (ps.currentState == PlayerStats.States.isDashing ||
            ps.currentState == PlayerStats.States.isSticking ||
            ps.currentState == PlayerStats.States.isGrapling) return true;

        PlayerData pd = PlayerData.Instance;
        if (pd != null)
        {
            if (Input.GetKey(pd.keybinds.leftKey) || Input.GetKey(pd.keybinds.rightKey)) return true;
        }
        else if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.dKey.isPressed) return true;
        }

        if (Keyboard.current != null)
        {
            if (Keyboard.current.leftArrowKey.isPressed || Keyboard.current.rightArrowKey.isPressed) return true;
        }

        return false;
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

        bool blockedByMovement = !CanZoomWhileMoving() && PlayerIsMoving();

        if (toggleMode)
        {
            if (blockedByMovement) Zooming = false;
            else if (KeyDown()) Zooming = !Zooming;
        }
        else
        {
            Zooming = KeyHeld() && !blockedByMovement;
        }
    }

    void LateUpdate()
    {
        if (cam == null) return;

        float target = defaultSize;
        if (Zooming)
        {
            int level = 0;
            PlayerData pd = PlayerData.Instance;
            if (pd != null && pd.zoomData != null) level = pd.zoomData.zoomLevel;
            level = Mathf.Clamp(level, 0, ZoomSizes.Length - 1);
            target = ZoomSizes[level];
        }

        cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, target, zoomSpeed);
    }
}