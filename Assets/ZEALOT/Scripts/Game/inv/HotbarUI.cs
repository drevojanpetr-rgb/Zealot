using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class HotbarUI : MonoBehaviour
{
    const float SlotSize = 80f;
    const float Gap = 6f;
    const float MarginRight = CoinUI.MarginRight + CoinUI.PanelWidth + 12f;
    const float MarginBottom = 30f;

    static readonly Key[] Keys =
    {
        Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4, Key.Digit5
    };

    readonly List<SlotView> slots = new List<SlotView>();
    RectTransform bar;
    Inventory subscribed;
    int builtSize = -1;

    void Awake()
    {
        var go = new GameObject("Hotbar", typeof(RectTransform));
        go.transform.SetParent(transform, false);

        bar = (RectTransform)go.transform;
        bar.anchorMin = bar.anchorMax = bar.pivot = new Vector2(1f, 0f);
        bar.anchoredPosition = new Vector2(-MarginRight, MarginBottom);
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

    void Rebuild(int size)
    {
        for (int i = 0; i < slots.Count; i++)
        {
            if (slots[i] != null) Destroy(slots[i].gameObject);
        }
        slots.Clear();
        builtSize = size;

        bar.sizeDelta = new Vector2(size * SlotSize + (size - 1) * Gap, SlotSize);
        for (int i = 0; i < size; i++)
        {
            slots.Add(SlotView.Create(bar, true, i, SlotSize, new Vector2(i * (SlotSize + Gap), 0f)));
        }
    }

    void Refresh()
    {
        var inv = Inventory.Instance;
        if (inv == null) return;
        if (inv.HotbarSize != builtSize) Rebuild(inv.HotbarSize);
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
            for (int i = 0; i < Keys.Length && i < inv.HotbarSize; i++)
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