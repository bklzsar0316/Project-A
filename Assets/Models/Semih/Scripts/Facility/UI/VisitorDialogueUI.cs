using System;
using Player;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Ziyaretci konusmasi. E: sonraki satir, son satirda pencereyi kapatir (once incelemek icin).</summary>
public class VisitorDialogueUI : MonoBehaviour
{
    [SerializeField] private Canvas canvas;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text lineText;
    [SerializeField] private Button nextButton;
    [SerializeField] private Button helpButton;
    [SerializeField] private Button rejectButton;
    [SerializeField] private Button inspectButton;

    private string[] _lines;
    private int _index;
    private int _changedFrame;
    private bool _canHelp;
    private Action _onHelp;
    private Action _onReject;

    public bool IsOpen { get; private set; }

    private void Awake()
    {
        canvas.enabled = false;
        nextButton.onClick.AddListener(Next);
        helpButton.onClick.AddListener(() => Finish(_onHelp));
        rejectButton.onClick.AddListener(() => Finish(_onReject));
        inspectButton.onClick.AddListener(Close);
    }

    private void OnDestroy()
    {
        if (InputController.Instance != null) InputController.Instance.CloseUIPressed -= OnClosePressed;
    }

    public void Open(string visitorName, string[] lines, bool canHelp, Action onHelp, Action onReject)
    {
        // Kapatan E basisi ayni karede yeniden acmasin.
        if (IsOpen || Time.frameCount == _changedFrame) return;

        IsOpen = true;
        _changedFrame = Time.frameCount;
        _lines = lines != null && lines.Length > 0 ? lines : new[] { "..." };
        _index = 0;
        _canHelp = canHelp;
        _onHelp = onHelp;
        _onReject = onReject;
        nameText.text = visitorName;
        ShowLine();
        canvas.enabled = true;

        InputController.Instance.CloseUIPressed += OnClosePressed;
        InputController.Instance.EnterUIMode();
    }

    public void Close()
    {
        if (!IsOpen) return;

        IsOpen = false;
        _changedFrame = Time.frameCount;
        canvas.enabled = false;
        InputController.Instance.CloseUIPressed -= OnClosePressed;
        InputController.Instance.ExitUIMode();
    }

    private void Next()
    {
        if (_index >= _lines.Length - 1) return;
        _index++;
        ShowLine();
    }

    private void ShowLine()
    {
        bool last = _index >= _lines.Length - 1;
        lineText.text = _lines[_index];
        nextButton.gameObject.SetActive(!last);
        helpButton.gameObject.SetActive(last && _canHelp);
        rejectButton.gameObject.SetActive(last);
        inspectButton.gameObject.SetActive(last);
    }

    private void Finish(Action action)
    {
        Close();
        action?.Invoke();
    }

    private void OnClosePressed()
    {
        if (Time.frameCount == _changedFrame) return;
        if (_index < _lines.Length - 1) Next();
        else Close();
    }
}
