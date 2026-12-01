using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class HotbarUI : MonoBehaviour
{
    const float SlotSize = 80f;
    const float Gap = 6f;
    const float MarginRight = 30f;
    const float MarginBottom = 30f;

    static readonly Key[] Keys =
    {
        Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4, Key.Digit5
    };

    readonly List<SlotView> slots = new List<SlotView>();
    Inventory subscribed;

    void Awake()
    {
        var go = new GameObject("Hotbar", typeof(RectTransform));
        go.transform.SetParent(transform, false);

        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(1f, 0f);
        rt.sizeDelta = new Vector2(Inventory.HotbarSize * SlotSize + (Inventory.HotbarSize - 1) * Gap, SlotSize);
        rt.anchoredPosition = new Vector2(-MarginRight, MarginBottom);

        for (int i = 0; i < Inventory.HotbarSize; i++)
        {
            slots.Add(SlotView.Create(rt, true, i, SlotSize, new Vector2(i * (SlotSize + Gap), 0f)));
        }
    }

    void Start()
    {
        var inv = Inventory.Instance;
        if (inv != null)
        {
            subscribed = inv;
            inv.Changed += Refresh;
        }
        Refresh();
    }

    void OnDestroy()
    {
        if (subscribed != null) subscribed.Changed -= Refresh;
    }

    void Refresh()
    {
        var inv = Inventory.Instance;
        if (inv == null) return;
        for (int i = 0; i < slots.Count; i++) slots[i].Refresh(i == inv.SelectedHotbar);
    }

    void Update()
    {
        var inv = Inventory.Instance;
        if (inv == null) return;
        if (Time.timeScale == 0f && !InventoryUI.IsOpen) return;

        var kb = Keyboard.current;
        if (kb != null)
        {
            for (int i = 0; i < Keys.Length; i++)
            {
                if (kb[Keys[i]].wasPressedThisFrame)
                {
                    inv.Select(i);
                    break;
                }
            }
        }

        var mouse = Mouse.current;
        if (mouse != null)
        {
            float s = mouse.scroll.ReadValue().y;
            if (s > 0.1f) inv.Scroll(-1);
            else if (s < -0.1f) inv.Scroll(1);
        }
    }
}