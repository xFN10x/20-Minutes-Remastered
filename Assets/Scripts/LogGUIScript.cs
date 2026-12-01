using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class LogGUIScript : MonoBehaviour
{
    public GameObject Log;

    private bool _ishovered;
    public bool IsHovered
    {
        get => _ishovered;
        set
        {
            if (_ishovered != value) // Only trigger when value actually changes
            {
                if (value) UnreadLogs = 0;
                _ishovered = value;
                if (_ishovered) OnPointerEnter();
                else OnPointerExit();
            }
        }
    }

    private InputAction pos;

    public Image LogAlertGradient;
    public Image LogAlertBG;
    public TextMeshProUGUI LogAlertText;

    public int _unreadlogs;
    public int UnreadLogs
    {
        get => _unreadlogs;
#pragma warning disable CS9266 // Property accessor should use 'field' because the other accessor is using it.
        set
#pragma warning restore CS9266 // Property accessor should use 'field' because the other accessor is using it.
        {
            _unreadlogs = value;
            LogAlertText.text = Convert.ToString(value);
            if (value == 1)
            {
                print("alert show");
                LogAlertBG.enabled = true;
                LogAlertText.enabled = true;
                LeanTween.value(LogAlertGradient.gameObject, new Color(0, 0, 0, 0), Color.white, 0.5f).setOnUpdate((Color c) =>
                {
                    LogAlertGradient.color = c;
                }).setEaseOutExpo();
            }
            else if (value == 0)
            {
                print("bye bye");
                LogAlertBG.enabled = false;
                LogAlertText.enabled = false;
                LeanTween.value(LogAlertGradient.gameObject, LogAlertGradient.color, new Color(0, 0, 0, 0), 0.5f).setOnUpdate((Color c2) =>
                {
                    LogAlertGradient.color = c2;
                }).setEaseOutExpo();
            }
        }
    }

    public void NewLogAdded()
    {
        if (IsHovered) return;
        UnreadLogs++;
    }
    public void OnPointerEnter()
    {
        LeanTween.cancel(Log);
        IsHovered = true;
        LeanTween.moveLocalY(Log, -371, 0.2f);
    }

    public void OnPointerExit()
    {
        LeanTween.cancel(Log);
        IsHovered = false;
        LeanTween.moveLocalY(Log, -1000, 0.2f);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pos = GetComponent<PlayerInput>().actions.FindAction("Point");
        IsHovered = false;
    }
    private void Update()
    {
        if (pos.ReadValue<Vector2>().y < GetComponent<RectTransform>().sizeDelta.y * -0.5f) IsHovered = true;
        else IsHovered = false;
    }
}
