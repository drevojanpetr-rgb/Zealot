using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class CursorStyle : MonoBehaviour
{
    const int Scale = 3;
    const int Grid = 16;
    const int StateCount = 3;
    const int HotX = 5;
    const int HotY = 1;

    static readonly string[] Shape =
    {
        "...KKKK.......",
        "...KWCK.......",
        "...KWgK.......",
        "...KCCK.......",
        "...KWgKKKK....",
        "...KWgKWgKKKK.",
        "...KWgKWgKWgKK",
        ".KKKWGGgGGgGgK",
        ".KWGGGGgGGgGgK",
        ".KWGGGCCCCGGgK",
        ".KKWGGGGGGGgKK",
        "..KWGGGGGGGgK.",
        "..KKWGGGGGgKK.",
        "...KWGCGGCgK..",
        "...KKKKKKKKK.."
    };

    const string PaletteKeys = "KWGgC";

    static readonly Color32[][] Palettes =
    {
        new Color32[]
        {
            new Color32(6, 10, 16, 255),
            new Color32(225, 238, 247, 255),
            new Color32(140, 156, 174, 255),
            new Color32(72, 86, 104, 255),
            new Color32(20, 230, 255, 255)
        },
        new Color32[]
        {
            new Color32(6, 10, 16, 255),
            new Color32(255, 255, 255, 255),
            new Color32(110, 225, 245, 255),
            new Color32(30, 150, 190, 255),
            new Color32(255, 255, 255, 255)
        },
        new Color32[]
        {
            new Color32(6, 10, 16, 255),
            new Color32(255, 235, 190, 255),
            new Color32(110, 120, 132, 255),
            new Color32(56, 66, 80, 255),
            new Color32(255, 176, 40, 255)
        }
    };

    static CursorStyle instance;

    readonly Texture2D[] textures = new Texture2D[StateCount];
    readonly List<RaycastResult> hits = new List<RaycastResult>();
    PointerEventData pointer;
    EventSystem pointerSystem;
    int applied = -1;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        if (instance != null) return;
        var go = new GameObject("CursorStyle");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<CursorStyle>();
    }

    void Awake()
    {
        for (int i = 0; i < StateCount; i++) textures[i] = Build(i);
        Apply(0);
    }

    void OnDestroy()
    {
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
        for (int i = 0; i < StateCount; i++)
        {
            if (textures[i] != null) Destroy(textures[i]);
        }
    }

    void OnApplicationFocus(bool focus)
    {
        if (focus && applied >= 0) Apply(applied);
    }

    void Update()
    {
        int state = GetState();
        if (state != applied) Apply(state);
    }

    void Apply(int state)
    {
        applied = state;
        Cursor.SetCursor(textures[state], new Vector2(HotX * Scale, HotY * Scale), CursorMode.Auto);
    }

    int GetState()
    {
        var mouse = Mouse.current;
        if (mouse == null) return 0;
        if (mouse.leftButton.isPressed) return 2;
        return OverClickable(mouse.position.ReadValue()) ? 1 : 0;
    }

    bool OverClickable(Vector2 position)
    {
        var es = EventSystem.current;
        if (es == null) return false;

        if (pointer == null || pointerSystem != es)
        {
            pointerSystem = es;
            pointer = new PointerEventData(es);
        }

        pointer.position = position;
        hits.Clear();
        es.RaycastAll(pointer, hits);
        if (hits.Count == 0) return false;

        GameObject top = hits[0].gameObject;
        if (top == null) return false;

        var selectable = top.GetComponentInParent<Selectable>();
        if (selectable != null && !selectable.IsInteractable()) return false;

        return ExecuteEvents.GetEventHandler<IPointerClickHandler>(top) != null
            || ExecuteEvents.GetEventHandler<IPointerDownHandler>(top) != null;
    }

    static Texture2D Build(int state)
    {
        int n = Grid * Scale;
        var pixels = new Color32[n * n];
        var palette = Palettes[state];

        for (int gy = 0; gy < Shape.Length; gy++)
        {
            string row = Shape[gy];
            for (int gx = 0; gx < row.Length; gx++)
            {
                int index = PaletteKeys.IndexOf(row[gx]);
                if (index < 0) continue;

                Color32 c = palette[index];
                for (int dy = 0; dy < Scale; dy++)
                {
                    for (int dx = 0; dx < Scale; dx++)
                    {
                        int px = gx * Scale + dx;
                        int py = (Grid - 1 - gy) * Scale + dy;
                        pixels[py * n + px] = c;
                    }
                }
            }
        }

        var tex = new Texture2D(n, n, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.SetPixels32(pixels);
        tex.Apply();
        return tex;
    }
}