using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// On the Player. Holds the items and switches them: 1 = sword, 2 = fireball book, 3 = ice book, Tab = list
public class Inventory : MonoBehaviour
{
    public static Dictionary<string, int> saved = new Dictionary<string, int>();   // static = survives scene loads, can be used from any script
    public static string equipped = "Sword";                               // what we were holding on the last floor
    public Dictionary<string, int> items => saved;

    SwordAttack swordAttack;
    FireballBook fireBook;
    IceBook iceBook;
    bool showUI, first = true;

    void Awake()
    {
        swordAttack = GetComponent<SwordAttack>();
        fireBook = GetComponent<FireballBook>();
        iceBook = GetComponent<IceBook>();
    }

    void Start()
    {
        if (!items.ContainsKey("Sword")) items["Sword"] = 1;
        if (SceneManager.GetActiveScene().name == "level-1")   
            items["Fireball Book"] = 1;
        if (SceneManager.GetActiveScene().name == "level-2")
            items["Fireball Book"] = 1;
        if (SceneManager.GetActiveScene().name == "EndGame")
        {
            items["Fireball Book"] = 1;
            items["Ice Book"] = 1;
        }
    }

    void Update()
    {
        if (first)   // new floor: hold what we were holding before
        {
            first = false;
            Equip(items.ContainsKey(equipped) ? equipped : "Sword");
        }

        var kb = Keyboard.current;
        if (kb.tabKey.wasPressedThisFrame) showUI = !showUI;

        if (DialogBox.IsOpen) return;
        if (kb.digit1Key.wasPressedThisFrame) Equip("Sword");
        if (kb.digit2Key.wasPressedThisFrame && items.ContainsKey("Fireball Book")) Equip("Fireball Book");
        if (kb.digit3Key.wasPressedThisFrame && items.ContainsKey("Ice Book")) Equip("Ice Book");
    }

    // Turns on the chosen item and turns everything else off
    public void Equip(string item)
    {
        equipped = item;
        swordAttack.enabled = item == "Sword";
        swordAttack.sword.gameObject.SetActive(item == "Sword");
        if (fireBook != null) fireBook.Show(item == "Fireball Book");
        if (iceBook != null) iceBook.Show(item == "Ice Book");
    }

    void OnGUI()
    {
        if (!showUI) return;
        GUI.Box(new Rect(20, 20, 200, 30 + items.Count * 25), "Inventory");
        int y = 50;
        foreach (var item in items)
        {
            GUI.Label(new Rect(30, y, 180, 25), item.Key + " x" + item.Value);
            y += 25;
        }
    }
    public void AddItem(string itemName)
    {
        items[itemName] = items.ContainsKey(itemName) ? items[itemName] + 1 : 1;
    }

    public bool RemoveItem(string itemName)
    {
        if (!items.ContainsKey(itemName)) return false;
        if (--items[itemName] <= 0) items.Remove(itemName);
        return true;
    }
}