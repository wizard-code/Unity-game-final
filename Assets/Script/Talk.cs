using UnityEngine;

public class Talk : MonoBehaviour
{
    public DialogBox dialogBox;
    [TextArea] public string[] lines;
    public bool onlyOnce = true;
    bool hasTalked;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player") || (onlyOnce && hasTalked)) return;
        hasTalked = true;
        dialogBox.Show("", lines);
    }
}