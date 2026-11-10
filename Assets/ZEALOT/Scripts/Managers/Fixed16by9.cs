
using UnityEngine;

[RequireComponent(typeof(Camera))]
public class Fixed16by9 : MonoBehaviour
{
    private const float TargetAspect = 16f / 9f;
    private Camera cam;

    private int lastWidth;
    private int lastHeight;

    void Awake()
    {
        cam = GetComponent<Camera>();
        ApplyAspectRatio();
    }

    void Update()
    {
        if (Screen.width != lastWidth || Screen.height != lastHeight)
        {
            ApplyAspectRatio();
        }
    }

    void ApplyAspectRatio()
    {
        lastWidth = Screen.width;
        lastHeight = Screen.height;

        float screenAspect = (float)Screen.width / Screen.height;
        float scaleHeight = screenAspect / TargetAspect;

        Rect rect = cam.rect;

        if (scaleHeight < 1f)
        {
            // Černé pruhy nahoře a dole
            rect.width = 1f;
            rect.height = scaleHeight;
            rect.x = 0f;
            rect.y = (1f - scaleHeight) / 2f;
        }
        else
        {
            // Černé pruhy po stranách
            float scaleWidth = 1f / scaleHeight;

            rect.width = scaleWidth;
            rect.height = 1f;
            rect.x = (1f - scaleWidth) / 2f;
            rect.y = 0f;
        }

        cam.rect = rect;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Color.black;
    }
}
