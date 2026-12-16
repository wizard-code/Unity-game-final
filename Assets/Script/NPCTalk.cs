using UnityEngine;

public class NPCTalk : MonoBehaviour
{
    public DialogBox dialogBox;
    [TextArea] public string[] lines;
    public FireballBook bookToGive; // leave empty on NPCs that don't give it

    bool hasTalked;

    void OnTriggerEnter(Collider other)
    {
        if (hasTalked || !other.CompareTag("Player")) return;
        hasTalked = true;
        dialogBox.Show("", lines, OnDone);
    }

    void OnDone()
    {
        if (bookToGive == null) return;
        Inventory.saved["Fireball Book"] = 1;   // save first
        bookToGive.Unlock();
        dialogBox.Show("", new[] { "You got the Fireball Book! Press 2 to equip, then click to cast." });
    }
}