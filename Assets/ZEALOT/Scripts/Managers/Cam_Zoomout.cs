using UnityEngine;
using UnityEngine.InputSystem;

public class CameraZoom : MonoBehaviour
{
    Camera cam;
    float defaultSize;

    [Range(2, 20)]
    public float zoomSize = 4f;

    [Range(0.01f, 0.2f)]
    public float zoomSpeed = 0.05f;

    private void Awake()
    {
        cam = Camera.main;
        if (cam == null) cam = GetComponent<Camera>();
        defaultSize = cam.orthographicSize;
    }

    private void LateUpdate()
    {
        if (cam == null) return;

        float target = defaultSize;

        if (PlayerData.Instance != null ? Input.GetKey(PlayerData.Instance.keybinds.zoomKey) : (Keyboard.current != null && Keyboard.current.cKey.isPressed))
        {
            target = zoomSize;
        }

        cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, target, zoomSpeed);
    }
}