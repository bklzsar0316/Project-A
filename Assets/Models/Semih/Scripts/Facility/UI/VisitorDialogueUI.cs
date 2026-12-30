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

    [Header("Cevap secenekleri")]
    [SerializeField] private GameObject replyPanel;
    [SerializeField] private Button[] replyButtons;

    private string[] _lines;
    private int _index;
    private int _changedFrame;
    private bool _canHelp;
    private bool _showingReplies;
    private Action _onHelp;
    private Action _onReject;
    private VisitorReplyOption[] _replyOptions;
    private Action<VisitorReplyOption> _onReplySelected;

    public bool IsOpen { get; private set; }

    private void Awake()
    {
        canvas.enabled = false;
        nextButton.onClick.AddListener(Next);
        helpButton.onClick.AddListener(OnHelpClicked);
        rejectButton.onClick.AddListener(() => Finish(_onReject));
        inspectButton.onClick.AddListener(Close);

        HideReplyPanel();
        if (replyButtons != null)
        {
            for (int i = 0; i < replyButtons.Length; i++)
            {
                if (replyButtons[i] == null) continue;
                int index = i;
                replyButtons[i].onClick.AddListener(() => SelectReply(index));
            }
        }
    }

    private void OnDestroy()
    {
        if (InputController.Instance != null) InputController.Instance.CloseUIPressed -= OnClosePressed;
    }

    public void Open(
        string visitorName,
        string[] lines,
        bool canHelp,
        Action onHelp,
        Action onReject,
        VisitorReplyOption[] replyOptions = null,
        Action<VisitorReplyOption> onReplySelected = null)
    {
        // Kapatan E basisi ayni karede yeniden acmasin.
        if (IsOpen || Time.frameCount == _changedFrame) return;

        IsOpen = true;
        _changedFrame = Time.frameCount;
        _lines = lines != null && lines.Length > 0 ? lines : new[] { "..." };
        _index = 0;
        _canHelp = canHelp;
        _showingReplies = false;
        _onHelp = onHelp;
        _onReject = onReject;
        _replyOptions = replyOptions;
        _onReplySelected = onReplySelected;
        nameText.text = visitorName;
        HideReplyPanel();
        ShowLine();
        canvas.enabled = true;

        InputController.Instance.CloseUIPressed += OnClosePressed;
        InputController.Instance.EnterUIMode();
    }

    public void Close()
    {
        if (!IsOpen) return;

        IsOpen = false;
        _showingReplies = false;
        _replyOptions = null;
        _onReplySelected = null;
        _changedFrame = Time.frameCount;
        HideReplyPanel();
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

    private void OnHelpClicked()
    {
        bool hasReplies = _replyOptions != null &&
                          _replyOptions.Length > 0 &&
                          replyButtons != null &&
                          replyButtons.Length > 0;
        if (hasReplies)
        {
            ShowReplies();
            return;
        }

        Finish(_onHelp);
    }

    private void ShowReplies()
    {
        _showingReplies = true;
        nextButton.gameObject.SetActive(false);
        helpButton.gameObject.SetActive(false);
        rejectButton.gameObject.SetActive(false);
        inspectButton.gameObject.SetActive(false);

        if (replyPanel != null) replyPanel.SetActive(true);

        for (int i = 0; i < replyButtons.Length; i++)
        {
            if (replyButtons[i] == null) continue;
            bool active = i < _replyOptions.Length && _replyOptions[i] != null;
            replyButtons[i].gameObject.SetActive(active);
            if (!active) continue;

            TMP_Text label = replyButtons[i].GetComponentInChildren<TMP_Text>();
            if (label != null) label.text = _replyOptions[i].Text;
        }
    }

    private void SelectReply(int index)
    {
        if (!_showingReplies || _replyOptions == null || index < 0 || index >= _replyOptions.Length) return;

        VisitorReplyOption chosen = _replyOptions[index];
        Action<VisitorReplyOption> callback = _onReplySelected;
        Close();
        callback?.Invoke(chosen);
    }

    private void HideReplyPanel()
    {
        if (replyPanel != null) replyPanel.SetActive(false);
    }

    private void Finish(Action action)
    {
        Close();
        action?.Invoke();
    }

    private void OnClosePressed()
    {
        if (Time.frameCount == _changedFrame) return;
        if (_showingReplies)
        {
            Close();
            return;
        }

        if (_index < _lines.Length - 1) Next();
        else Close();
    }
}
