using UnityEngine;

public class PlayerInputSectionUI : MonoBehaviour
{
    [Header("Joueur cible")]
    public int playerIndex = 0;

    [Header("Sections")]
    public GameObject keyboardSection;
    public GameObject gamepadSection;

    private void Awake()
    {
        if (keyboardSection != null) keyboardSection.SetActive(false);
        if (gamepadSection != null) gamepadSection.SetActive(false);
    }

    private void OnEnable()
    {
        ControllerAssignmentUI.OnAssignmentChanged += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        ControllerAssignmentUI.OnAssignmentChanged -= Refresh;
    }

    private void Refresh()
    {
        bool isKeyboard;

        if (InputManager.Instance != null)
            isKeyboard = InputManager.Instance.GetSettings(playerIndex).preferredControlScheme == "Keyboard&Mouse";
        else
            isKeyboard = playerIndex == 0;

        if (keyboardSection != null) keyboardSection.SetActive(isKeyboard);
        if (gamepadSection  != null) gamepadSection.SetActive(!isKeyboard);
    }
}
