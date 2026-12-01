using System.Collections.Generic;
using UnityEngine;

public class ItemData
{
    public readonly int id;
    public readonly string name;
    public readonly int maxStack;
    public readonly Color color;

    ItemData(int id, string name, int maxStack, Color color)
    {
        this.id = id;
        this.name = name;
        this.maxStack = maxStack;
        this.color = color;
    }

    static readonly ItemData[] all =
    {
        new ItemData(1, "Defensive Potion", 20, new Color(0.35f, 0.55f, 0.95f)),
        new ItemData(2, "Shield", 20, new Color(0.6f, 0.6f, 0.65f)),
        new ItemData(3, "Monster", 20, new Color(0.25f, 0.8f, 0.35f)),
        new ItemData(4, "Cloud", 20, new Color(0.85f, 0.9f, 1f)),
        new ItemData(5, "Grapler", 20, new Color(0.65f, 0.45f, 0.25f)),
        new ItemData(6, "Checkpoint", 20, new Color(0.95f, 0.85f, 0.2f)),
        new ItemData(7, "Health Potion", 20, new Color(0.9f, 0.2f, 0.25f)),
        new ItemData(8, "Launch Pad", 20, new Color(0.95f, 0.55f, 0.15f)),
        new ItemData(9, "White Monster", 20, new Color(0.95f, 0.95f, 0.95f)),
        new ItemData(10, "Prismatic Monster", 20, new Color(0.8f, 0.4f, 0.95f))
    };

    public static IReadOnlyList<ItemData> All => all;

    public static ItemData Get(int id)
    {
        for (int i = 0; i < all.Length; i++)
        {
            if (all[i].id == id) return all[i];
        }
        return null;
    }
}