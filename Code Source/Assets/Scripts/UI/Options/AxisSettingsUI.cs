using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AxisSettingsUI : MonoBehaviour
{
    [Header("Joueur cible")]
    public int playerIndex = 0;

    [Header("Sensibilité souris")]
    public Slider mouseSliderX;
    public Slider mouseSliderY;
    public TMP_Text mouseXLabel;
    public TMP_Text mouseYLabel;

    [Header("Sensibilité manette")]
    public Slider gamepadSliderX;
    public Slider gamepadSliderY;
    public TMP_Text gamepadXLabel;
    public TMP_Text gamepadYLabel;

    [Header("Inversion / Deadzone")]
    public Toggle invertXToggle;
    public Toggle invertYToggle;
    public Slider deadzoneSlider;
    public TMP_Text deadzoneLabel;

    private bool _loading;

    private void OnEnable()
    {
        ControllerAssignmentUI.OnAssignmentChanged += OnAssignmentChanged;

        if (InputManager.Instance == null) return;

        _loading = true;
        Populate();
        _loading = false;

        mouseSliderX.onValueChanged.AddListener(OnMouseSensXChanged);
        mouseSliderY.onValueChanged.AddListener(OnMouseSensYChanged);
        gamepadSliderX.onValueChanged.AddListener(OnGamepadSensXChanged);
        gamepadSliderY.onValueChanged.AddListener(OnGamepadSensYChanged);
        invertXToggle.onValueChanged.AddListener(OnInvertXChanged);
        invertYToggle.onValueChanged.AddListener(OnInvertYChanged);
        deadzoneSlider.onValueChanged.AddListener(OnDeadzoneChanged);
    }

    private void OnDisable()
    {
        ControllerAssignmentUI.OnAssignmentChanged -= OnAssignmentChanged;

        mouseSliderX.onValueChanged.RemoveListener(OnMouseSensXChanged);
        mouseSliderY.onValueChanged.RemoveListener(OnMouseSensYChanged);
        gamepadSliderX.onValueChanged.RemoveListener(OnGamepadSensXChanged);
        gamepadSliderY.onValueChanged.RemoveListener(OnGamepadSensYChanged);
        invertXToggle.onValueChanged.RemoveListener(OnInvertXChanged);
        invertYToggle.onValueChanged.RemoveListener(OnInvertYChanged);
        deadzoneSlider.onValueChanged.RemoveListener(OnDeadzoneChanged);
    }

    private void OnAssignmentChanged()
    {
        if (InputManager.Instance == null) return;
        _loading = true;
        Populate();
        _loading = false;
    }

    private void Populate()
    {
        InputControlSettings s = InputManager.Instance.GetSettings(playerIndex);

        mouseSliderX.value = s.mouseSensitivityX;
        mouseSliderY.value = s.mouseSensitivityY;
        gamepadSliderX.value = s.gamepadSensitivityX;
        gamepadSliderY.value = s.gamepadSensitivityY;
        invertXToggle.isOn = s.invertX;
        invertYToggle.isOn = s.invertY;
        deadzoneSlider.value = s.deadzone;

        UpdateLabels(s);
    }

    private void UpdateLabels(InputControlSettings s)
    {
        if (mouseXLabel   != null) mouseXLabel.text = $"Mouse X : {s.mouseSensitivityX:F2}";
        if (mouseYLabel   != null) mouseYLabel.text = $"Mouse Y : {s.mouseSensitivityY:F2}";
        if (gamepadXLabel != null) gamepadXLabel.text = $"Gamepad X : {s.gamepadSensitivityX:F1}";
        if (gamepadYLabel != null) gamepadYLabel.text = $"Gamepad Y : {s.gamepadSensitivityY:F1}";
        if (deadzoneLabel != null) deadzoneLabel.text = $"Deadzone : {s.deadzone:F2}";
    }

    private void OnMouseSensXChanged(float v)
    {
        if (_loading) return;
        InputManager.Instance.GetSettings(playerIndex).mouseSensitivityX = v;
        if (mouseXLabel != null) mouseXLabel.text = $"Mouse X : {v:F2}";
        InputManager.Instance.SaveSettings(playerIndex);
    }

    private void OnMouseSensYChanged(float v)
    {
        if (_loading) return;
        InputManager.Instance.GetSettings(playerIndex).mouseSensitivityY = v;
        if (mouseYLabel != null) mouseYLabel.text = $"Mouse Y : {v:F2}";
        InputManager.Instance.SaveSettings(playerIndex);
    }

    private void OnGamepadSensXChanged(float v)
    {
        if (_loading) return;
        InputManager.Instance.GetSettings(playerIndex).gamepadSensitivityX = v;
        if (gamepadXLabel != null) gamepadXLabel.text = $"Gamepad X : {v:F1}";
        InputManager.Instance.SaveSettings(playerIndex);
    }

    private void OnGamepadSensYChanged(float v)
    {
        if (_loading) return;
        InputManager.Instance.GetSettings(playerIndex).gamepadSensitivityY = v;
        if (gamepadYLabel != null) gamepadYLabel.text = $"Gamepad Y : {v:F1}";
        InputManager.Instance.SaveSettings(playerIndex);
    }

    private void OnInvertXChanged(bool v)
    {
        if (_loading) return;
        InputManager.Instance.GetSettings(playerIndex).invertX = v;
        InputManager.Instance.SaveSettings(playerIndex);
    }

    private void OnInvertYChanged(bool v)
    {
        if (_loading) return;
        InputManager.Instance.GetSettings(playerIndex).invertY = v;
        InputManager.Instance.SaveSettings(playerIndex);
    }

    private void OnDeadzoneChanged(float v)
    {
        if (_loading) return;
        InputManager.Instance.GetSettings(playerIndex).deadzone = v;
        if (deadzoneLabel != null) deadzoneLabel.text = $"Deadzone : {v:F2}";
        InputManager.Instance.SaveSettings(playerIndex);
    }
}
