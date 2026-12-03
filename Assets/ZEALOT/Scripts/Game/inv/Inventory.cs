using System;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    [Serializable]
    public class Slot
    {
        public int itemId;
        public int count;
        public bool IsEmpty => itemId == 0 || count <= 0;

        public void Clear()
        {
            itemId = 0;
            count = 0;
        }
    }

    public const int HotbarMax = 5;
    public const int BaseHotbarSize = 2;
    public const int HotbarSkillId = 21;
    public const int BaseInventorySize = 18;

    public static Inventory Instance { get; private set; }
    public event Action Changed;

    [SerializeField] Slot[] hotbar;
    [SerializeField] Slot[] inventory;
    [SerializeField] int selected;

    public int HotbarSize => hotbar.Length;
    public int InventorySize => inventory.Length;
    public int SelectedHotbar => selected;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Bootstrap()
    {
        if (Instance != null) return;
        var go = new GameObject("Inventory");
        go.AddComponent<Inventory>();
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        hotbar = new Slot[BaseHotbarSize];
        for (int i = 0; i < hotbar.Length; i++) hotbar[i] = new Slot();
        inventory = new Slot[BaseInventorySize];
        for (int i = 0; i < inventory.Length; i++) inventory[i] = new Slot();
        selected = 0;
    }

    void Update()
    {
        if (Instance != this) return;
        var pd = PlayerData.Instance;
        if (pd == null || pd.skillLevels == null || pd.skillLevels.Length <= HotbarSkillId) return;
        SetHotbarSize(BaseHotbarSize + pd.skillLevels[HotbarSkillId]);
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    Slot[] Area(bool isHotbar)
    {
        return isHotbar ? hotbar : inventory;
    }

    bool Valid(bool isHotbar, int index)
    {
        var a = Area(isHotbar);
        return a != null && index >= 0 && index < a.Length;
    }

    public int GetItemId(bool isHotbar, int index)
    {
        if (!Valid(isHotbar, index)) return 0;
        var s = Area(isHotbar)[index];
        return s.IsEmpty ? 0 : s.itemId;
    }

    public int GetCount(bool isHotbar, int index)
    {
        if (!Valid(isHotbar, index)) return 0;
        var s = Area(isHotbar)[index];
        return s.IsEmpty ? 0 : s.count;
    }

    public int CountOf(int itemId)
    {
        int total = 0;
        for (int i = 0; i < hotbar.Length; i++)
        {
            if (!hotbar[i].IsEmpty && hotbar[i].itemId == itemId) total += hotbar[i].count;
        }
        for (int i = 0; i < inventory.Length; i++)
        {
            if (!inventory[i].IsEmpty && inventory[i].itemId == itemId) total += inventory[i].count;
        }
        return total;
    }

    public int TotalItems()
    {
        int total = 0;
        for (int i = 0; i < hotbar.Length; i++)
        {
            if (!hotbar[i].IsEmpty) total += hotbar[i].count;
        }
        for (int i = 0; i < inventory.Length; i++)
        {
            if (!inventory[i].IsEmpty) total += inventory[i].count;
        }
        return total;
    }

    public bool CanAdd(int itemId, int amount)
    {
        if (amount <= 0) return true;
        var data = ItemData.Get(itemId);
        if (data == null) return false;

        int space = 0;
        for (int i = 0; i < hotbar.Length; i++) space += FreeSpace(hotbar[i], data);
        for (int i = 0; i < inventory.Length; i++) space += FreeSpace(inventory[i], data);
        return space >= amount;
    }

    static int FreeSpace(Slot s, ItemData data)
    {
        if (s.IsEmpty) return data.maxStack;
        if (s.itemId == data.id) return Mathf.Max(0, data.maxStack - s.count);
        return 0;
    }

    public int Add(int itemId, int amount)
    {
        if (amount <= 0) return 0;
        var data = ItemData.Get(itemId);
        if (data == null) return amount;

        int left = amount;
        left = FillExisting(hotbar, data, left);
        left = FillExisting(inventory, data, left);
        left = FillEmpty(hotbar, data, left);
        left = FillEmpty(inventory, data, left);

        if (left != amount) Changed?.Invoke();
        return left;
    }

    static int FillExisting(Slot[] area, ItemData data, int left)
    {
        for (int i = 0; i < area.Length && left > 0; i++)
        {
            var s = area[i];
            if (s.IsEmpty || s.itemId != data.id || s.count >= data.maxStack) continue;
            int take = Mathf.Min(left, data.maxStack - s.count);
            s.count += take;
            left -= take;
        }
        return left;
    }

    static int FillEmpty(Slot[] area, ItemData data, int left)
    {
        for (int i = 0; i < area.Length && left > 0; i++)
        {
            var s = area[i];
            if (!s.IsEmpty) continue;
            int take = Mathf.Min(left, data.maxStack);
            s.itemId = data.id;
            s.count = take;
            left -= take;
        }
        return left;
    }

    public int Remove(bool isHotbar, int index, int amount)
    {
        if (!Valid(isHotbar, index) || amount <= 0) return 0;
        var s = Area(isHotbar)[index];
        if (s.IsEmpty) return 0;

        int removed = Mathf.Min(amount, s.count);
        s.count -= removed;
        if (s.count <= 0) s.Clear();
        Changed?.Invoke();
        return removed;
    }

    public int RemoveOne(bool isHotbar, int index)
    {
        int id = GetItemId(isHotbar, index);
        if (id == 0) return 0;
        Remove(isHotbar, index, 1);
        return id;
    }

    public void Move(bool fromHotbar, int from, bool toHotbar, int to)
    {
        if (!Valid(fromHotbar, from) || !Valid(toHotbar, to)) return;
        if (fromHotbar == toHotbar && from == to) return;

        var a = Area(fromHotbar)[from];
        var b = Area(toHotbar)[to];
        if (a.IsEmpty) return;

        if (b.IsEmpty)
        {
            b.itemId = a.itemId;
            b.count = a.count;
            a.Clear();
        }
        else if (a.itemId == b.itemId)
        {
            var data = ItemData.Get(a.itemId);
            int max = data != null ? data.maxStack : int.MaxValue;
            int take = Mathf.Min(a.count, Mathf.Max(0, max - b.count));
            if (take == 0) return;
            b.count += take;
            a.count -= take;
            if (a.count <= 0) a.Clear();
        }
        else
        {
            int tempId = a.itemId;
            int tempCount = a.count;
            a.itemId = b.itemId;
            a.count = b.count;
            b.itemId = tempId;
            b.count = tempCount;
        }
        Changed?.Invoke();
    }

    public void Select(int index)
    {
        index = Mathf.Clamp(index, 0, hotbar.Length - 1);
        if (index == selected) return;
        selected = index;
        Changed?.Invoke();
    }

    public void Scroll(int direction)
    {
        if (direction == 0) return;
        int step = direction > 0 ? 1 : -1;
        int n = hotbar.Length;
        selected = ((selected + step) % n + n) % n;
        Changed?.Invoke();
    }

    public void SetHotbarSize(int size)
    {
        size = Mathf.Min(size, HotbarMax);
        if (size <= hotbar.Length) return;
        int old = hotbar.Length;
        Array.Resize(ref hotbar, size);
        for (int i = old; i < size; i++) hotbar[i] = new Slot();
        Changed?.Invoke();
    }

    public void SetInventorySize(int size)
    {
        if (size <= inventory.Length) return;
        int old = inventory.Length;
        Array.Resize(ref inventory, size);
        for (int i = old; i < size; i++) inventory[i] = new Slot();
        Changed?.Invoke();
    }

    [ContextMenu("Test: pridat 25 kusu od kazdeho itemu")]
    void TestAddAll()
    {
        foreach (var d in ItemData.All) Add(d.id, 25);
    }

    [ContextMenu("Test: vycistit vse")]
    void TestClear()
    {
        for (int i = 0; i < hotbar.Length; i++) hotbar[i].Clear();
        for (int i = 0; i < inventory.Length; i++) inventory[i].Clear();
        Changed?.Invoke();
    }
}