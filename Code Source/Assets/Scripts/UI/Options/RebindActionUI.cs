using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class RebindActionUI : MonoBehaviour
{
    [Header("Action cible")]
    public InputActionReference actionReference;
    public int playerIndex  = 0;
    public int bindingIndex = 0;
    public string displayName  = "";
    public bool isReadOnly = false;

    private string ActionMapName => actionReference?.action.actionMap.name ?? string.Empty;
    private string ActionName    => actionReference?.action.name ?? string.Empty;

    [Header("Références UI")]
    public TMP_Text actionLabel;
    public TMP_Text bindingLabel;
    public Button rebindButton;
    public Button cancelButton;

    public static bool IsRebinding { get; private set; }

    private InputActionRebindingExtensions.RebindingOperation _rebindOperation;
    private string _pathBeforeRebind;

    private void Start()
    {
        if (actionReference == null) return;

        if (actionLabel != null)
            actionLabel.text = string.IsNullOrEmpty(displayName) ? ActionName : displayName;

        if (isReadOnly && rebindButton != null)
        {
            rebindButton.gameObject.SetActive(false);
            if (cancelButton != null) cancelButton.gameObject.SetActive(false);
        }

        InputManager.OnBindingsChanged += RefreshBindingLabel;
        RefreshBindingLabel();
    }

    private void OnDestroy()
    {
        InputManager.OnBindingsChanged -= RefreshBindingLabel;
        _rebindOperation?.Dispose();
    }

    public void StartRebind()
    {
        if (InputManager.Instance == null) return;

        InputActionAsset asset = InputManager.Instance.GetClonedAsset(playerIndex);
        if (asset == null) return;

        InputAction action = asset.FindAction(ActionMapName + "/" + ActionName);
        if (action == null)
        {
            Debug.LogWarning($"[RebindActionUI] Action introuvable : {ActionMapName}/{ActionName}");
            return;
        }

        var bindings = action.bindings;
        _pathBeforeRebind = bindingIndex < bindings.Count
            ? (bindings[bindingIndex].hasOverrides
                ? bindings[bindingIndex].overridePath
                : bindings[bindingIndex].effectivePath)
            : string.Empty;

        asset.Disable();
        IsRebinding = true;
        InputManager.Instance.SetPlayerInputActive(playerIndex, false);

        rebindButton.interactable = false;
        cancelButton.gameObject.SetActive(true);
        if (bindingLabel != null)
            bindingLabel.text = "Input a key...";

        StartCoroutine(StartRebindNextFrame(action, asset));
    }

    private IEnumerator StartRebindNextFrame(InputAction action, InputActionAsset asset)
    {
        yield return null;

        string scheme = InputManager.Instance?.GetSettings(playerIndex).preferredControlScheme ?? "Keyboard&Mouse";
        bool isGamepad = scheme == "Gamepad";

        var op = action
            .PerformInteractiveRebinding(bindingIndex)
            .WithCancelingThrough("<Keyboard>/escape")
            .WithControlsExcluding("<Mouse>/leftButton")
            .WithControlsExcluding("<Mouse>/press")
            .WithControlsExcluding("<Pointer>/press")
            .OnMatchWaitForAnother(0.1f)
            .OnComplete(op => FinishRebind(op, action, asset))
            .OnCancel(op  => AbortRebind(op, asset));

        if (isGamepad)
        {
            op = op.WithControlsExcluding("<Keyboard>/*")
                   .WithControlsExcluding("<Mouse>/*");
        }
        else
        {
            op = op.WithControlsExcluding("<Gamepad>/*");
        }

        _rebindOperation = op.Start();
    }

    private void FinishRebind(
        InputActionRebindingExtensions.RebindingOperation op,
        InputAction action,
        InputActionAsset asset)
    {
        string newPath = bindingIndex < action.bindings.Count
            ? action.bindings[bindingIndex].overridePath ?? string.Empty
            : string.Empty;

        InputManager.Instance.ApplyBindingOverride(
            playerIndex, ActionMapName, ActionName, bindingIndex, newPath);

        InputManager.Instance.SaveSettings(playerIndex);

        IsRebinding = false;
        op.Dispose();
        asset.Enable();
        InputManager.Instance.SetPlayerInputActive(playerIndex, true);

        rebindButton.interactable = true;
        cancelButton.gameObject.SetActive(false);
        RefreshBindingLabel();
    }

    public void CancelRebind()
    {
        _rebindOperation?.Cancel();
    }

    private void AbortRebind(
        InputActionRebindingExtensions.RebindingOperation op,
        InputActionAsset asset)
    {
        InputManager.Instance.ApplyBindingOverride(
            playerIndex, ActionMapName, ActionName, bindingIndex, _pathBeforeRebind);
        InputManager.Instance.SaveSettings(playerIndex);

        IsRebinding = false;
        op.Dispose();
        asset.Enable();
        InputManager.Instance.SetPlayerInputActive(playerIndex, true);

        rebindButton.interactable = true;
        cancelButton.gameObject.SetActive(false);
        RefreshBindingLabel();
    }

    private void RefreshBindingLabel()
    {
        if (bindingLabel == null || InputManager.Instance == null) return;

        InputActionAsset asset = InputManager.Instance.GetClonedAsset(playerIndex);
        if (asset == null) return;

        InputAction action = asset.FindAction(ActionMapName + "/" + ActionName);
        if (action == null) { bindingLabel.text = "---"; return; }

        var bindings = action.bindings;
        if (bindingIndex >= bindings.Count) { bindingLabel.text = "---"; return; }

        string path = bindings[bindingIndex].hasOverrides
            ? bindings[bindingIndex].overridePath
            : bindings[bindingIndex].effectivePath;

        bindingLabel.text = InputControlPath.ToHumanReadableString(
            path,
            InputControlPath.HumanReadableStringOptions.OmitDevice);
    }
}
