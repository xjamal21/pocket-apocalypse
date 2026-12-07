using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class KeybindButtonUI : MonoBehaviour
{
    [SerializeField] private string actionName = "Move Up";
    [SerializeField] private KeyCode currentKey = KeyCode.W;
    [SerializeField] private KeyCode defaultKey = KeyCode.W;

    [Header("UI References")]
    [SerializeField] private Button rebindButton;
    [SerializeField] private TMP_Text keyLabelText;
    [SerializeField] private TMP_Text warningText;
    [SerializeField] private string listeningText = "...";
    [SerializeField] private KeyCode cancelKey = KeyCode.Escape;
    [SerializeField] private float warningDuration = 2.5f;

    public string ActionName => actionName;
    public KeyCode CurrentKey => currentKey;
    public KeyCode DefaultKey => defaultKey;
    public bool IsListening { get; private set; }

    public event Action<KeybindButtonUI, KeyCode> OnKeyRebound;

    private static readonly HashSet<KeybindButtonUI> allButtons = new HashSet<KeybindButtonUI>();
    private static KeybindButtonUI activeListener;
    private Coroutine warningCoroutine;

    private void Awake()
    {
        if (rebindButton == null)
            rebindButton = GetComponent<Button>();

        if (keyLabelText == null && rebindButton != null)
            keyLabelText = rebindButton.GetComponentInChildren<TMP_Text>();

        if (warningText != null)
            warningText.gameObject.SetActive(false);

        RefreshLabel();
    }

    private void OnEnable()
    {
        allButtons.Add(this);

        if (rebindButton != null)
            rebindButton.onClick.AddListener(BeginListening);

        RefreshLabel();
    }

    private void OnDisable()
    {
        allButtons.Remove(this);

        if (rebindButton != null)
            rebindButton.onClick.RemoveListener(BeginListening);

        CancelListening();
    }

    public void BeginListening()
    {
        if (activeListener != null && activeListener != this)
            activeListener.CancelListening();

        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(null);

        IsListening = true;
        activeListener = this;

        if (keyLabelText != null)
            keyLabelText.text = listeningText;

        StopAllCoroutines();
        StartCoroutine(ListenForFirstKey());
    }

    public void CancelListening()
    {
        if (!IsListening)
            return;

        StopAllCoroutines();
        IsListening = false;

        if (activeListener == this)
            activeListener = null;

        RefreshLabel();
    }

    private IEnumerator ListenForFirstKey()
    {
        yield return null;

        while (IsListening)
        {
            if (cancelKey != KeyCode.None && Input.GetKeyDown(cancelKey))
            {
                CancelListening();
                yield break;
            }

            KeyCode captured = GetFirstPressedKeyCodeSafe();
            if (captured != KeyCode.None && !IsMouseButton(captured))
            {
                KeybindButtonUI conflict = FindDuplicateKeyOwner(captured);

                IsListening = false;
                if (activeListener == this)
                    activeListener = null;

                SetKey(captured, notify: true);

                if (conflict != null)
                {
                    ShowDuplicateWarning($"{FormatKeyCode(captured)} is also bound to {conflict.ActionName}");
                }

                yield break;
            }

            yield return null;
        }
    }

    private static KeyCode GetFirstPressedKeyCodeSafe()
    {
        foreach (KeyCode code in Enum.GetValues(typeof(KeyCode)))
        {
            if (code == KeyCode.None || IsMouseButton(code))
                continue;

            try
            {
                if (Input.GetKeyDown(code))
                    return code;
            }
            catch
            {
                // Skip unsupported KeyCode entries on current device/platform
            }
        }

        return KeyCode.None;
    }

    private KeybindButtonUI FindDuplicateKeyOwner(KeyCode candidateKey)
    {
        foreach (KeybindButtonUI button in allButtons)
        {
            if (button == null || button == this || !button.isActiveAndEnabled)
                continue;

            if (button.CurrentKey == candidateKey)
                return button;
        }

        return null;
    }

    public void ShowDuplicateWarning(string message)
    {
        Debug.LogWarning($"[Keybind Warning] {message}", this);

        if (warningText == null)
            return;

        warningText.text = message;
        warningText.gameObject.SetActive(true);

        if (warningCoroutine != null)
            StopCoroutine(warningCoroutine);

        warningCoroutine = StartCoroutine(HideWarningAfterDelay());
    }

    private IEnumerator HideWarningAfterDelay()
    {
        yield return new WaitForSecondsRealtime(warningDuration);

        if (warningText != null)
            warningText.gameObject.SetActive(false);

        warningCoroutine = null;
    }

    public void SetKey(KeyCode newKey, bool notify = false)
    {
        currentKey = newKey;
        RefreshLabel();

        if (notify)
            OnKeyRebound?.Invoke(this, currentKey);
    }

    public void ResetToDefaultKey(bool notify = false)
    {
        SetKey(defaultKey, notify);
    }

    public void RefreshLabel()
    {
        if (keyLabelText == null)
            return;

        keyLabelText.text = IsListening ? listeningText : FormatKeyCode(currentKey);
    }

    private static bool IsMouseButton(KeyCode code)
    {
        return code >= KeyCode.Mouse0 && code <= KeyCode.Mouse6;
    }

    private static string FormatKeyCode(KeyCode code)
    {
        return code switch
        {
            KeyCode.Alpha0 => "0",
            KeyCode.Alpha1 => "1",
            KeyCode.Alpha2 => "2",
            KeyCode.Alpha3 => "3",
            KeyCode.Alpha4 => "4",
            KeyCode.Alpha5 => "5",
            KeyCode.Alpha6 => "6",
            KeyCode.Alpha7 => "7",
            KeyCode.Alpha8 => "8",
            KeyCode.Alpha9 => "9",
            KeyCode.LeftShift or KeyCode.RightShift => "Shift",
            KeyCode.LeftControl or KeyCode.RightControl => "Ctrl",
            KeyCode.LeftAlt or KeyCode.RightAlt => "Alt",
            KeyCode.Return or KeyCode.KeypadEnter => "Enter",
            _ => code.ToString()
        };
    }
}