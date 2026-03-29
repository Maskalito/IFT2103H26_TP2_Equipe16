using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class ControllerAssignmentUI : MonoBehaviour
{
    [Header("Labels")]
    public TMP_Text labelP1;
    public TMP_Text labelP2;

    [Header("Bouton multijoueur")]
    public Button btnSwap;

    [Header("Bouton solo")]
    public Button btnSwitchSolo;

    [Header("Connexion manette")]
    public Button btnConnectGamepad;
    public TMP_Text btnConnectGamepadLabel;

    public static event System.Action OnAssignmentChanged;

    private bool _isWaitingForGamepad;
    private Coroutine _connectTimeoutCoroutine;

    private void OnEnable()
    {
        if (btnSwap != null) btnSwap.onClick.AddListener(Swap);
        if (btnSwitchSolo != null) btnSwitchSolo.onClick.AddListener(SwitchSolo);
        if (btnConnectGamepad != null) btnConnectGamepad.onClick.AddListener(OnConnectGamepadClicked);

        InputSystem.onDeviceChange += OnDeviceChange;

        Refresh();
    }

    private void OnDisable()
    {
        if (btnSwap != null) btnSwap.onClick.RemoveListener(Swap);
        if (btnSwitchSolo != null) btnSwitchSolo.onClick.RemoveListener(SwitchSolo);
        if (btnConnectGamepad != null) btnConnectGamepad.onClick.RemoveListener(OnConnectGamepadClicked);

        InputSystem.onDeviceChange -= OnDeviceChange;

        if (_connectTimeoutCoroutine != null)
        {
            StopCoroutine(_connectTimeoutCoroutine);
            _connectTimeoutCoroutine = null;
        }
        _isWaitingForGamepad = false;
    }

    private void OnDeviceChange(InputDevice device, InputDeviceChange change)
    {
        if (device is not Gamepad) return;

        if (change == InputDeviceChange.Added && _isWaitingForGamepad)
        {
            if (_connectTimeoutCoroutine != null)
            {
                StopCoroutine(_connectTimeoutCoroutine);
                _connectTimeoutCoroutine = null;
            }
            _isWaitingForGamepad = false;
        }

        Refresh();
    }

    private void OnConnectGamepadClicked()
    {
        if (_isWaitingForGamepad) return;

        _isWaitingForGamepad = true;
        if (btnConnectGamepadLabel != null)
            btnConnectGamepadLabel.text = "Connecting...";

        _connectTimeoutCoroutine = StartCoroutine(ConnectionTimeout());
    }

    private IEnumerator ConnectionTimeout()
    {
        yield return new WaitForSecondsRealtime(3f);

        _isWaitingForGamepad = false;
        _connectTimeoutCoroutine = null;

        if (Gamepad.all.Count == 0)
        {
            if (btnConnectGamepadLabel != null)
                btnConnectGamepadLabel.text = "No gamepad found";

            yield return new WaitForSecondsRealtime(2.5f);

            if (btnConnectGamepadLabel != null && btnConnectGamepad != null && btnConnectGamepad.gameObject.activeSelf)
                btnConnectGamepadLabel.text = "Connect gamepad";
        }
    }

    private void Swap()
    {
        if (InputManager.Instance == null) return;

        string p1Scheme = InputManager.Instance.GetSettings(0).preferredControlScheme;
        string p2Scheme = InputManager.Instance.GetSettings(1).preferredControlScheme;

        InputManager.Instance.SetPreferredControlScheme(0, p2Scheme);
        InputManager.Instance.SetPreferredControlScheme(1, p1Scheme);
        InputManager.Instance.SaveSettings(0);
        InputManager.Instance.SaveSettings(1);

        Refresh();
        OnAssignmentChanged?.Invoke();
    }

    private void SwitchSolo()
    {
        if (InputManager.Instance == null) return;

        string current = InputManager.Instance.GetSettings(0).preferredControlScheme;
        string next = current == "Gamepad" ? "Keyboard&Mouse" : "Gamepad";

        InputManager.Instance.SetPreferredControlScheme(0, next);
        InputManager.Instance.SaveSettings(0);

        Refresh();
        OnAssignmentChanged?.Invoke();
    }

    private void Refresh()
    {
        bool isGameScene  = SceneManager.GetActiveScene().name == "GameScene";
        bool isMultiplayer = !isGameScene || GameManager.Instance == null || GameManager.Instance.IsMultiplayer;
        bool hasGamepad   = Gamepad.all.Count > 0;

        string p1Scheme, p2Scheme;
        if (InputManager.Instance != null)
        {
            p1Scheme = InputManager.Instance.GetSettings(0).preferredControlScheme;
            p2Scheme = InputManager.Instance.GetSettings(1).preferredControlScheme;
        }
        else
        {
            p1Scheme = "Keyboard&Mouse";
            p2Scheme = "Gamepad";
        }

        if (labelP1 != null)
            labelP1.text = $"Joueur 1 : {DisplayName(p1Scheme)}";

        if (isMultiplayer)
        {
            if (labelP2 != null)
            {
                labelP2.gameObject.SetActive(hasGamepad);
                if (hasGamepad)
                    labelP2.text = $"Joueur 2 : {DisplayName(p2Scheme)}";
            }

            if (btnSwap != null)
                btnSwap.gameObject.SetActive(hasGamepad);

            if (btnConnectGamepad != null)
            {
                btnConnectGamepad.gameObject.SetActive(!hasGamepad);
                if (!hasGamepad && !_isWaitingForGamepad && btnConnectGamepadLabel != null)
                    btnConnectGamepadLabel.text = "Connect gamepad";
            }

            if (btnSwitchSolo != null)
                btnSwitchSolo.gameObject.SetActive(false);
        }
        else
        {
            if (labelP2 != null)       labelP2.gameObject.SetActive(false);
            if (btnSwap != null)       btnSwap.gameObject.SetActive(false);
            if (btnSwitchSolo != null) btnSwitchSolo.gameObject.SetActive(hasGamepad);

            if (btnConnectGamepad != null)
            {
                btnConnectGamepad.gameObject.SetActive(!hasGamepad);
                if (!hasGamepad && !_isWaitingForGamepad && btnConnectGamepadLabel != null)
                    btnConnectGamepadLabel.text = "Connect gamepad";
            }
        }
    }

    private static string DisplayName(string scheme) =>
        scheme == "Gamepad" ? "Gamepad" : "Keyboard/Mouse";
}
