using System;
using Player;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Gun sonu ozeti ve oyun sonu ekrani.</summary>
public class DaySummaryUI : MonoBehaviour
{
    [SerializeField] private Canvas canvas;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private TMP_Text earnedText;
    [SerializeField] private TMP_Text rentText;
    [SerializeField] private TMP_Text moneyText;
    [SerializeField] private TMP_Text sanityText;
    [SerializeField] private Button actionButton;
    [SerializeField] private TMP_Text actionText;

    private Action _onAction;

    public bool IsOpen => canvas.enabled;

    private void Awake()
    {
        canvas.enabled = false;
        actionButton.onClick.AddListener(OnActionClicked);
    }

    /// <param name="rent">null ise kira gunu tamamlanmadigi icin istenmemistir.</param>
    public void Show(string title, string message, int earned, int? rent, int money, float sanity, float maxSanity,
        string actionLabel, Action onAction)
    {
        titleText.text = title;
        messageText.text = message;
        earnedText.text = "+" + earned + " TL";
        rentText.text = rent.HasValue ? "-" + rent.Value + " TL" : "-";
        moneyText.text = money + " TL";
        sanityText.text = Mathf.CeilToInt(sanity) + " / " + Mathf.CeilToInt(maxSanity);
        actionText.text = actionLabel;
        _onAction = onAction;
        canvas.enabled = true;
        InputController.Instance.EnterUIMode();
    }

    private void OnActionClicked()
    {
        if (!canvas.enabled) return;
        canvas.enabled = false;
        InputController.Instance.ExitUIMode();
        Action action = _onAction;
        _onAction = null;
        action?.Invoke();
    }
}
