using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public static InputManager Instance { get; private set; }
    public InputActionAsset templateActionAsset;

    public static event System.Action OnBindingsChanged;
    private const int MAX_PLAYERS = 2;
    private InputControlSettings[] _settings = new InputControlSettings[MAX_PLAYERS];
    private InputActionAsset[] _clonedAssets = new InputActionAsset[MAX_PLAYERS];
    private PlayerInput[] _registeredPlayers = new PlayerInput[MAX_PLAYERS];

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        for (int i = 0; i < MAX_PLAYERS; i++)
        {
            LoadSettings(i);

            if (templateActionAsset != null)
            {
                _clonedAssets[i] = Instantiate(templateActionAsset);
                ApplyOverridesToAsset(i, _clonedAssets[i]);
            }
        }
    }

    public Vector2 ProcessLook(int playerIndex, Vector2 raw, bool isGamepad)
    {
        InputControlSettings s = _settings[playerIndex];

        if (raw.magnitude < s.deadzone)
            return Vector2.zero;

        float sensX = isGamepad ? s.gamepadSensitivityX : s.mouseSensitivityX;
        float sensY = isGamepad ? s.gamepadSensitivityY : s.mouseSensitivityY;

        float processedX = raw.x * sensX * (s.invertX ? -1f : 1f);
        float processedY = raw.y * sensY * (s.invertY ? -1f : 1f);

        return new Vector2(processedX, processedY);
    }

    public Vector2 ProcessMove(int playerIndex, Vector2 raw)
    {
        if (raw.magnitude < _settings[playerIndex].deadzone)
            return Vector2.zero;
        return raw;
    }

    public void RegisterPlayer(int playerIndex, PlayerInput playerInput)
    {
        if (playerIndex < 0 || playerIndex >= MAX_PLAYERS) return;
        _registeredPlayers[playerIndex] = playerInput;

        ApplyOverridesToAsset(playerIndex, playerInput.actions);

        string scheme = _settings[playerIndex].preferredControlScheme;
        if (!string.IsNullOrEmpty(scheme))
        {
            try
            {
                playerInput.neverAutoSwitchControlSchemes = true;
                playerInput.SwitchCurrentControlScheme(scheme, GetDevicesForScheme(scheme, playerIndex));
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"[InputManager] Impossible de basculer vers '{scheme}': {e.Message}");
            }
        }
    }

    public void ApplyBindingOverride(
        int playerIndex,
        string actionMapName,
        string actionName,
        int bindingIndex,
        string newEffectivePath)
    {
        string normalizedPath = NormalizePath(newEffectivePath);

        InputControlSettings s = _settings[playerIndex];
        string key = BuildKey(actionMapName, actionName, bindingIndex);

        if (!string.IsNullOrEmpty(normalizedPath))
            ResolveConflicts(playerIndex, key, normalizedPath);

        var existing = s.bindingOverrides.Find(e => e.key == key);
        if (existing != null)
            existing.effectivePath = normalizedPath;
        else
            s.bindingOverrides.Add(new InputControlSettings.BindingOverrideEntry
                { key = key, effectivePath = normalizedPath });

        if (_clonedAssets[playerIndex] != null)
            ApplyOverridesToAsset(playerIndex, _clonedAssets[playerIndex]);

        if (_registeredPlayers[playerIndex] != null)
            ApplyOverridesToAsset(playerIndex, _registeredPlayers[playerIndex].actions);

        OnBindingsChanged?.Invoke();
    }

    private static string NormalizePath(string path)
    {
        if (string.IsNullOrEmpty(path) || !path.StartsWith("/")) return path;

        var control = InputSystem.FindControl(path);
        if (control == null) return path;

        string layout     = control.device.layout;
        string controlRel = control.path.Substring(control.device.path.Length).TrimStart('/');
        return $"<{layout}>/{controlRel}";
    }

    private void ResolveConflicts(int playerIndex, string targetKey, string newPath)
    {
        InputActionAsset asset = _clonedAssets[playerIndex];
        if (asset == null) return;

        InputControlSettings s = _settings[playerIndex];

        foreach (var map in asset.actionMaps)
        {
            foreach (var action in map.actions)
            {
                for (int i = 0; i < action.bindings.Count; i++)
                {
                    var binding = action.bindings[i];
                    if (binding.isComposite) continue;

                    string existingPath = NormalizePath(binding.hasOverrides
                        ? binding.overridePath
                        : binding.effectivePath);

                    if (existingPath != newPath) continue;

                    string conflictKey = BuildKey(map.name, action.name, i);
                    if (conflictKey == targetKey) continue;

                    var entry = s.bindingOverrides.Find(e => e.key == conflictKey);
                    if (entry != null)
                        entry.effectivePath = string.Empty;
                    else
                        s.bindingOverrides.Add(new InputControlSettings.BindingOverrideEntry
                            { key = conflictKey, effectivePath = string.Empty });
                }
            }
        }
    }

    public void SetPreferredControlScheme(int playerIndex, string schemeName)
    {
        _settings[playerIndex].preferredControlScheme = schemeName;

        if (_registeredPlayers[playerIndex] != null)
        {
            try
            {
                _registeredPlayers[playerIndex].neverAutoSwitchControlSchemes = true;
                _registeredPlayers[playerIndex]
                    .SwitchCurrentControlScheme(schemeName, GetDevicesForScheme(schemeName, playerIndex));
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"[InputManager] Impossible de basculer vers '{schemeName}': {e.Message}");
            }
        }
    }

    private static InputDevice[] GetDevicesForScheme(string scheme, int playerIndex = 0)
    {
        if (scheme == "Gamepad")
        {
            if (Gamepad.all.Count == 0) return System.Array.Empty<InputDevice>();
            int idx = playerIndex < Gamepad.all.Count ? playerIndex : 0;
            return new[] { (InputDevice)Gamepad.all[idx] };
        }

        var devices = new System.Collections.Generic.List<InputDevice>();
        if (Keyboard.current != null) devices.Add(Keyboard.current);
        if (Mouse.current    != null) devices.Add(Mouse.current);
        return devices.ToArray();
    }

    public InputControlSettings GetSettings(int playerIndex)
        => _settings[Mathf.Clamp(playerIndex, 0, MAX_PLAYERS - 1)];

    public InputActionAsset GetClonedAsset(int playerIndex)
        => _clonedAssets[Mathf.Clamp(playerIndex, 0, MAX_PLAYERS - 1)];

    public void SetPlayerInputActive(int playerIndex, bool active)
    {
        if (playerIndex < 0 || playerIndex >= MAX_PLAYERS) return;
        if (_registeredPlayers[playerIndex] == null) return;

        if (active)
            _registeredPlayers[playerIndex].ActivateInput();
        else
            _registeredPlayers[playerIndex].DeactivateInput();
    }

    public void SaveSettings(int playerIndex)
    {
        string json = JsonUtility.ToJson(_settings[playerIndex]);
        PlayerPrefs.SetString("InputSettings_P" + playerIndex, json);
        PlayerPrefs.Save();
    }

    public void LoadSettings(int playerIndex)
    {
        string key = "InputSettings_P" + playerIndex;
        if (PlayerPrefs.HasKey(key))
        {
            _settings[playerIndex] =
                JsonUtility.FromJson<InputControlSettings>(PlayerPrefs.GetString(key));
        }
        else
        {
            _settings[playerIndex] = new InputControlSettings();
            _settings[playerIndex].preferredControlScheme =
                playerIndex == 0 ? "Keyboard&Mouse" : "Gamepad";
        }
    }

    private void ApplyOverridesToAsset(int playerIndex, InputActionAsset asset)
    {
        foreach (var entry in _settings[playerIndex].bindingOverrides)
        {
            string[] parts = entry.key.Split('/');
            if (parts.Length != 3) continue;
            if (!int.TryParse(parts[2], out int bindingIdx)) continue;

            InputAction action = asset.FindAction(parts[0] + "/" + parts[1]);
            if (action == null) continue;

            if (bindingIdx >= action.bindings.Count) continue;

            action.ApplyBindingOverride(bindingIdx,
                new InputBinding { overridePath = entry.effectivePath });
        }
    }

    private static string BuildKey(string actionMapName, string actionName, int bindingIndex)
        => $"{actionMapName}/{actionName}/{bindingIndex}";
}
