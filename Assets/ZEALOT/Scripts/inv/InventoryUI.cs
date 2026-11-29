using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    const string GameScene = "MainArea";
    const int Columns = 6;
    const float SlotSize = 80f;
    const float Gap = 8f;
    const float Pad = 24f;
    const float TitleH = 48f;

    static int closeFrame = -1;

    public static InventoryUI Instance { get; private set; }
    public static RectTransform Root { get; private set; }
    public static bool IsOpen { get; private set; }
    public static bool BlocksPause => IsOpen || Time.frameCount == closeFrame;

    readonly List<SlotView> slots = new List<SlotView>();
    readonly List<MonoBehaviour> frozen = new List<MonoBehaviour>();
    GameObject dimmer;
    RectTransform panel;
    RectTransform tooltip;
    Text tooltipText;
    int builtSize = -1;
    int tipKey = -1;
    float prevScale = 1f;
    Inventory subscribed;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Hook()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
        Build(SceneManager.GetActiveScene());
    }

    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Build(scene);
    }

    static void Build(Scene scene)
    {
        if (scene.name != GameScene || Instance != null) return;

        var go = new GameObject("InventoryCanvas", typeof(RectTransform));
        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = -1;

        var scaler = go.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        go.AddComponent<GraphicRaycaster>();
        go.AddComponent<InventoryUI>();
        go.AddComponent<HotbarUI>();
    }

    void Awake()
    {
        Instance = this;
        Root = (RectTransform)transform;

        dimmer = new GameObject("Dimmer", typeof(RectTransform), typeof(Image));
        dimmer.transform.SetParent(transform, false);
        SlotView.Stretch((RectTransform)dimmer.transform, 0f);
        dimmer.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.5882353f);

        var p = new GameObject("Panel", typeof(RectTransform), typeof(Image));
        p.transform.SetParent(dimmer.transform, false);
        panel = (RectTransform)p.transform;
        panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(0.5f, 0.5f);
        panel.anchoredPosition = Vector2.zero;
        p.GetComponent<Image>().color = new Color(0.07f, 0.07f, 0.09f, 0.96f);

        var title = SlotView.NewText(panel, "Title", 30, TextAnchor.MiddleCenter, Color.white);
        title.text = "Inventory";
        var tr = (RectTransform)title.transform;
        tr.anchorMin = new Vector2(0f, 1f);
        tr.anchorMax = new Vector2(1f, 1f);
        tr.pivot = new Vector2(0.5f, 1f);
        tr.anchoredPosition = new Vector2(0f, -8f);
        tr.sizeDelta = new Vector2(0f, TitleH - 8f);

        var t = new GameObject("Tooltip", typeof(RectTransform), typeof(Image));
        t.transform.SetParent(transform, false);
        tooltip = (RectTransform)t.transform;
        tooltip.anchorMin = tooltip.anchorMax = new Vector2(0.5f, 0.5f);
        tooltip.sizeDelta = new Vector2(280f, 76f);
        var ti = t.GetComponent<Image>();
        ti.color = new Color(0.05f, 0.05f, 0.07f, 0.95f);
        ti.raycastTarget = false;
        tooltipText = SlotView.NewText(tooltip, "Text", 24, TextAnchor.MiddleLeft, Color.white);
        SlotView.Stretch((RectTransform)tooltipText.transform, 12f);
        t.SetActive(false);

        dimmer.SetActive(false);
    }

    void Start()
    {
        var inv = Inventory.Instance;
        if (inv != null)
        {
            subscribed = inv;
            inv.Changed += RefreshAll;
        }
        RefreshAll();
    }

    void OnDestroy()
    {
        if (subscribed != null) subscribed.Changed -= RefreshAll;
        if (IsOpen)
        {
            UnfreezePlayer();
            Time.timeScale = prevScale;
            IsOpen = false;
        }
        if (Instance == this)
        {
            Instance = null;
            Root = null;
        }
    }

    void RefreshAll()
    {
        var inv = Inventory.Instance;
        if (inv == null) return;
        if (inv.InventorySize != builtSize) Rebuild(inv.InventorySize);
        for (int i = 0; i < slots.Count; i++) slots[i].Refresh(false);
    }

    void Rebuild(int size)
    {
        for (int i = 0; i < slots.Count; i++)
        {
            if (slots[i] != null) Destroy(slots[i].gameObject);
        }
        slots.Clear();
        builtSize = size;

        int rows = Mathf.CeilToInt(size / (float)Columns);
        float width = Pad * 2f + Columns * SlotSize + (Columns - 1) * Gap;
        float height = TitleH + Pad + rows * SlotSize + (rows - 1) * Gap;
        panel.sizeDelta = new Vector2(width, height);

        for (int i = 0; i < size; i++)
        {
            int c = i % Columns;
            int r = i / Columns;
            var pos = new Vector2(Pad + c * (SlotSize + Gap), -(TitleH + r * (SlotSize + Gap)));
            slots.Add(SlotView.Create(panel, false, i, SlotSize, pos));
        }
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb != null)
        {
            if (OpenPressed(kb))
            {
                if (IsOpen) Close();
                else if (Time.timeScale > 0f) Open();
            }
            else if (IsOpen && kb.escapeKey.wasPressedThisFrame)
            {
                Close();
            }
        }
        UpdateTooltip();
    }

        static bool OpenPressed(UnityEngine.InputSystem.Keyboard kb)
    {
        var pd = PlayerData.Instance;
        return pd != null ? Input.GetKeyDown(pd.keybinds.inventoryKey) : kb.eKey.wasPressedThisFrame;
    }

    void Open()
    {
        prevScale = Time.timeScale;
        Time.timeScale = 0f;
        IsOpen = true;
        FreezePlayer();
        dimmer.SetActive(true);
        RefreshAll();
    }

    void Close()
    {
        SlotView.CancelDrag();
        IsOpen = false;
        closeFrame = Time.frameCount;
        UnfreezePlayer();
        dimmer.SetActive(false);
        tooltip.gameObject.SetActive(false);
        tipKey = -1;
        Time.timeScale = prevScale;
    }

    void FreezePlayer()
    {
        frozen.Clear();
        var pm = FindFirstObjectByType<PlayerMovement>();
        if (pm == null) return;

        var comps = pm.GetComponents<MonoBehaviour>();
        for (int i = 0; i < comps.Length; i++)
        {
            var b = comps[i];
            if (b == null || !b.enabled || b is PlayerStats) continue;
            b.enabled = false;
            frozen.Add(b);
        }
    }

    void UnfreezePlayer()
    {
        for (int i = 0; i < frozen.Count; i++)
        {
            if (frozen[i] != null) frozen[i].enabled = true;
        }
        frozen.Clear();
    }

    void UpdateTooltip()
    {
        var hv = SlotView.Hovered;
        var inv = Inventory.Instance;
        int id = 0;
        int count = 0;

        if (hv != null && inv != null && !SlotView.Dragging && (IsOpen || hv.isHotbar))
        {
            id = inv.GetItemId(hv.isHotbar, hv.index);
            count = inv.GetCount(hv.isHotbar, hv.index);
        }

        var data = id != 0 ? ItemData.Get(id) : null;
        if (data == null)
        {
            if (tooltip.gameObject.activeSelf) tooltip.gameObject.SetActive(false);
            tipKey = -1;
            return;
        }

        if (!tooltip.gameObject.activeSelf)
        {
            tooltip.gameObject.SetActive(true);
            tooltip.SetAsLastSibling();
        }

        int key = id * 100000 + count;
        if (key != tipKey)
        {
            tipKey = key;
            tooltipText.text = data.name + "\n" + count + " / " + data.maxStack;
        }

        var mouse = Mouse.current;
        if (mouse == null) return;

        Vector2 local;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(Root, mouse.position.ReadValue(), null, out local)) return;

        float px = local.x > 0f ? 1f : 0f;
        float py = local.y < 0f ? 0f : 1f;
        tooltip.pivot = new Vector2(px, py);
        tooltip.anchoredPosition = local + new Vector2(px > 0.5f ? -16f : 16f, py < 0.5f ? 16f : -16f);
    }
}

public class SlotView : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    static readonly Color Normal = new Color(0.35f, 0.35f, 0.4f, 1f);
    static readonly Color Selected = new Color(1f, 0.85f, 0.3f, 1f);
    static readonly Dictionary<int, Sprite> sprites = new Dictionary<int, Sprite>();
    static Font font;
    static SlotView dragSource;
    static GameObject ghost;

    public static SlotView Hovered { get; private set; }
    public static bool Dragging => dragSource != null;

    public bool isHotbar;
    public int index;

    Image border;
    Image icon;
    Text countText;
    Text keyText;

    public static SlotView Create(Transform parent, bool hotbar, int idx, float size, Vector2 pos)
    {
        var go = new GameObject("Slot" + idx, typeof(RectTransform), typeof(Image), typeof(SlotView));
        go.transform.SetParent(parent, false);

        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 1f);
        rt.sizeDelta = new Vector2(size, size);
        rt.anchoredPosition = pos;

        var v = go.GetComponent<SlotView>();
        v.isHotbar = hotbar;
        v.index = idx;
        v.border = go.GetComponent<Image>();
        v.border.color = Normal;

        var bg = new GameObject("Bg", typeof(RectTransform), typeof(Image));
        bg.transform.SetParent(go.transform, false);
        Stretch((RectTransform)bg.transform, 3f);
        var bgi = bg.GetComponent<Image>();
        bgi.color = new Color(0.1f, 0.1f, 0.13f, 0.95f);
        bgi.raycastTarget = false;

        var ic = new GameObject("Icon", typeof(RectTransform), typeof(Image));
        ic.transform.SetParent(go.transform, false);
        Stretch((RectTransform)ic.transform, size * 0.16f);
        v.icon = ic.GetComponent<Image>();
        v.icon.raycastTarget = false;
        v.icon.preserveAspect = true;
        v.icon.enabled = false;

        v.countText = NewText(go.transform, "Count", Mathf.RoundToInt(size * 0.28f), TextAnchor.LowerRight, Color.white);
        v.countText.gameObject.AddComponent<Outline>().effectColor = Color.black;

        if (hotbar)
        {
            v.keyText = NewText(go.transform, "Key", Mathf.RoundToInt(size * 0.22f), TextAnchor.UpperLeft, new Color(0.8f, 0.8f, 0.85f, 1f));
            v.keyText.text = ((idx + 1) % 10).ToString();
        }

        return v;
    }

    public static void Stretch(RectTransform rt, float inset)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(inset, inset);
        rt.offsetMax = new Vector2(-inset, -inset);
    }

    public static Text NewText(Transform parent, string name, int size, TextAnchor anchor, Color color)
    {
        if (font == null)
        {
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font == null) font = Font.CreateDynamicFontFromOSFont("Arial", 16);
        }

        var go = new GameObject(name, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        Stretch((RectTransform)go.transform, 5f);

        var t = go.GetComponent<Text>();
        t.font = font;
        t.fontSize = size;
        t.alignment = anchor;
        t.color = color;
        t.raycastTarget = false;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        return t;
    }

    static Sprite LoadSprite(int id)
    {
        Sprite s;
        if (sprites.TryGetValue(id, out s)) return s;
        s = Resources.Load<Sprite>("Items/" + id);
        sprites[id] = s;
        return s;
    }

    public void Refresh(bool selected)
    {
        var inv = Inventory.Instance;
        int id = inv != null ? inv.GetItemId(isHotbar, index) : 0;
        int count = inv != null ? inv.GetCount(isHotbar, index) : 0;
        var data = id != 0 ? ItemData.Get(id) : null;

        if (data == null)
        {
            icon.enabled = false;
            countText.text = "";
        }
        else
        {
            var sp = LoadSprite(id);
            icon.enabled = true;
            icon.sprite = sp;
            icon.color = sp != null ? Color.white : data.color;
            countText.text = count > 1 ? count.ToString() : "";
        }

        border.color = selected ? Selected : Normal;
    }

    public void OnPointerEnter(PointerEventData e)
    {
        Hovered = this;
    }

    public void OnPointerExit(PointerEventData e)
    {
        if (Hovered == this) Hovered = null;
    }

    public void OnPointerClick(PointerEventData e)
    {
        if (!isHotbar || e.button != PointerEventData.InputButton.Left) return;
        if (Time.timeScale == 0f && !InventoryUI.IsOpen) return;
        var inv = Inventory.Instance;
        if (inv != null) inv.Select(index);
    }

    public void OnBeginDrag(PointerEventData e)
    {
        if (!InventoryUI.IsOpen || e.button != PointerEventData.InputButton.Left) return;
        var inv = Inventory.Instance;
        if (inv == null || InventoryUI.Root == null || inv.GetItemId(isHotbar, index) == 0) return;

        dragSource = this;
        ghost = new GameObject("DragGhost", typeof(RectTransform), typeof(Image));
        ghost.transform.SetParent(InventoryUI.Root, false);

        var gi = ghost.GetComponent<Image>();
        gi.raycastTarget = false;
        gi.sprite = icon.sprite;
        var c = icon.color;
        c.a = 0.85f;
        gi.color = c;

        ((RectTransform)ghost.transform).sizeDelta = new Vector2(64f, 64f);
        ghost.transform.SetAsLastSibling();
        MoveGhost(e);
    }

    public void OnDrag(PointerEventData e)
    {
        MoveGhost(e);
    }

    public void OnEndDrag(PointerEventData e)
    {
        CancelDrag();
    }

    public void OnDrop(PointerEventData e)
    {
        if (dragSource == null) return;
        var inv = Inventory.Instance;
        if (inv == null) return;
        inv.Move(dragSource.isHotbar, dragSource.index, isHotbar, index);
    }

    void OnDestroy()
    {
        if (dragSource == this) CancelDrag();
        if (Hovered == this) Hovered = null;
    }

    static void MoveGhost(PointerEventData e)
    {
        if (ghost == null || InventoryUI.Root == null) return;
        Vector2 p;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(InventoryUI.Root, e.position, null, out p))
        {
            ((RectTransform)ghost.transform).anchoredPosition = p;
        }
    }

    public static void CancelDrag()
    {
        if (ghost != null) Destroy(ghost);
        ghost = null;
        dragSource = null;
    }
}