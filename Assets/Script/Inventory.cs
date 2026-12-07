using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class Inventory : MonoBehaviour
{
    static Dictionary<string, int> saved = new Dictionary<string, int>();
    public Dictionary<string, int> items => saved;
    bool showUI;
    public string[] startingItems = { "Sword" };

    void Start()
    {
        foreach (string item in startingItems)
            if (!items.ContainsKey(item)) AddItem(item);   // only if not already owned

        Debug.Log("Inventory on load: " + string.Join(", ", items.Keys));
    }

    public void AddItem(string itemName, int amount = 1)
    {
        if (items.ContainsKey(itemName)) items[itemName] += amount;
        else items[itemName] = amount;
        Debug.Log($"Picked up {itemName} (x{items[itemName]})");
    }

    public bool RemoveItem(string itemName, int amount = 1)
    {
        if (!items.ContainsKey(itemName) || items[itemName] < amount) return false;
        items[itemName] -= amount;
        if (items[itemName] <= 0) items.Remove(itemName);
        return true;
    }

    void Update()
    {
        if (Keyboard.current.tabKey.wasPressedThisFrame) showUI = !showUI;
    }

    void OnGUI()
    {
        if (!showUI) return;
        GUI.Box(new Rect(20, 20, 200, 30 + items.Count * 25), "Inventory");
        int y = 50;
        foreach (var item in items)
        {
            GUI.Label(new Rect(30, y, 180, 25), $"{item.Key} x{item.Value}");
            y += 25;
        }
    }

    public int TotalItems()
    {
        int total = 0;
        foreach (var count in items.Values) total += count;
        return total;
    }
}