using System;
using UnityEngine;
using TMPro;

public class DialogBox : MonoBehaviour
{
    public static bool IsOpen;

    public GameObject panel;
    public TMP_Text bodyText;

    string speaker;
    string[] lines;
    int index;
    Action onFinished;

    void Start() { panel.SetActive(false); IsOpen = false; }

    public void Show(string speaker, string[] lines, Action onFinished = null)
    {
        if (lines == null || lines.Length == 0) return;
        this.speaker = speaker;
        this.lines = lines;
        this.onFinished = onFinished;
        index = 0;
        IsOpen = true;
        panel.SetActive(true);
        ShowLine();
    }

    void LateUpdate()
    {
        if (!IsOpen || !Input.GetKeyDown(KeyCode.Space)) return;

        index++;
        if (index >= lines.Length) Hide();
        else ShowLine();
    }

    void ShowLine()
    {
        bodyText.text = string.IsNullOrEmpty(speaker) ? lines[index] : lines[index];
    }

    void Hide()
    {
        IsOpen = false;
        panel.SetActive(false);
        var done = onFinished;
        onFinished = null;
        done?.Invoke();
    }
}