using System;
using System.Collections.Generic;

/// <summary>Plain C# rule class: testable without pressing Play.</summary>
public class Inventory
{
    private readonly Dictionary<string, int> items = new Dictionary<string, int>();

    public event Action<string> ItemAdded;

    public bool Has(string itemName) => items.TryGetValue(itemName, out int n) && n > 0;

    public int Count(string itemName) => items.TryGetValue(itemName, out int n) ? n : 0;

    public void Add(string itemName)
    {
        items[itemName] = Count(itemName) + 1;
        ItemAdded?.Invoke(itemName);
    }

    public void Clear() => items.Clear();
}
