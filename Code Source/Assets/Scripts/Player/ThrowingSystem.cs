using UnityEngine;
using UnityEngine.InputSystem;

public class ThrowingSystem : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform throwOrigin;
    [SerializeField] private Transform playerCamera;
    [SerializeField] private Canvas playerCanvas;
    private LineRenderer trajectoryLine;
    private ThrowPowerBar powerBar;

    [Header("Throw Settings")]
    [SerializeField] private float holdTimeToAim = 1f;
    [SerializeField] private float minThrowForce = 5f;
    [SerializeField] private float maxThrowForce = 20f;
    [SerializeField] private float powerOscillationSpeed = 2f;

    [Header("Trajectory Settings")]
    [SerializeField] private int trajectoryPoints = 30;
    [SerializeField] private float trajectoryTimeStep = 0.1f;
    [SerializeField] private LayerMask trajectoryCollisionMask;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip throwSound;
    [SerializeField] private AudioClip impactSound;
    [SerializeField] private AudioClip glassBreakSound;

    private Inventory _inventory;
    private PlayerInput _playerInput;
    private InputAction _dropAction;

    private bool _wasDropPressed;
    private float _holdStartTime;
    private bool _isAiming;
    private float _currentPower;
    private bool _powerIncreasing = true;

    public bool IsAiming => _isAiming;

    void Start()
    {
        _inventory = GetComponent<Inventory>();
        _playerInput = GetComponent<PlayerInput>();

        LoadConfig();

        _dropAction = _playerInput.actions.FindAction("Drop");

        if (trajectoryLine == null)
            CreateTrajectoryLine();
        else
            trajectoryLine.enabled = false;

        if (powerBar == null)
            CreatePowerBar();
        else
            powerBar.Hide();
    }

    private void LoadConfig()
    {
        var config = GameManager.Instance?.gameConfig;
        if (config?.throwingConfig == null) return;

        var tc = config.throwingConfig;
        holdTimeToAim = tc.holdTimeToAim;
        minThrowForce = tc.minThrowForce;
        maxThrowForce = tc.maxThrowForce;
        powerOscillationSpeed = tc.powerOscillationSpeed;
        trajectoryPoints = tc.trajectoryPoints;
        trajectoryTimeStep = tc.trajectoryTimeStep;
    }

    private void CreateTrajectoryLine()
    {
        GameObject lineObj = new GameObject("TrajectoryLine");
        lineObj.transform.SetParent(transform);

        trajectoryLine = lineObj.AddComponent<LineRenderer>();
        trajectoryLine.useWorldSpace = true;
        trajectoryLine.startWidth = 0.08f;
        trajectoryLine.endWidth = 0.02f;
        trajectoryLine.positionCount = 0;
        trajectoryLine.numCapVertices = 4;
        trajectoryLine.numCornerVertices = 4;

        Shader lineShader = Shader.Find("Sprites/Default");
        if (lineShader == null)
            lineShader = Shader.Find("UI/Default");
        if (lineShader == null)
            lineShader = Shader.Find("Unlit/Color");

        Material lineMat = new Material(lineShader);
        lineMat.color = new Color(1f, 0.5f, 0f, 1f);
        trajectoryLine.material = lineMat;
        trajectoryLine.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        trajectoryLine.receiveShadows = false;

        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new GradientColorKey[] { new GradientColorKey(Color.yellow, 0f), new GradientColorKey(Color.red, 1f) },
            new GradientAlphaKey[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0.3f, 1f) }
        );
        trajectoryLine.colorGradient = gradient;

        trajectoryLine.enabled = false;
    }

    private void CreatePowerBar()
    {
        if (playerCanvas != null)
        {
            powerBar = ThrowPowerBar.Create(playerCanvas.transform);
            return;
        }

        Canvas[] allCanvases = FindObjectsByType<Canvas>(FindObjectsSortMode.None);
        Canvas targetCanvas = null;

        foreach (var c in allCanvases)
        {
            if (c.renderMode == RenderMode.ScreenSpaceOverlay &&
                (c.name.Contains("HUD") || c.name.Contains("UI") || c.name.Contains("Canvas")))
            {
                targetCanvas = c;
                break;
            }
        }

        if (targetCanvas == null && allCanvases.Length > 0)
        {
            foreach (var c in allCanvases)
            {
                if (c.renderMode == RenderMode.ScreenSpaceOverlay)
                {
                    targetCanvas = c;
                    break;
                }
            }
        }

        if (targetCanvas != null)
            powerBar = ThrowPowerBar.Create(targetCanvas.transform);
    }

    void Update()
    {
        if (PauseMenuController.IsPaused) return;
        if (_dropAction == null) return;

        bool isDropPressed = _dropAction.IsPressed();

        if (isDropPressed && !_wasDropPressed)
        {
            OnDropPressed();
        }
        else if (!isDropPressed && _wasDropPressed)
        {
            OnDropReleased();
        }

        _wasDropPressed = isDropPressed;

        if (isDropPressed && !_isAiming && _holdStartTime > 0)
        {
            float holdTime = Time.time - _holdStartTime;
            if (holdTime >= holdTimeToAim)
                EnterAimMode();
        }

        if (_isAiming)
        {
            UpdatePowerOscillation();
            UpdateTrajectoryLine();
        }
    }

    private void OnDropPressed()
    {
        if (!_inventory.HasSelectedItem()) return;
        _holdStartTime = Time.time;
    }

    private void OnDropReleased()
    {
        if (_isAiming)
        {
            ThrowItem();
            ExitAimMode();
        }
        else if (_holdStartTime > 0 && _inventory.HasSelectedItem())
        {
            _inventory.DropSelectedItem();
        }

        _holdStartTime = 0;
    }

    private void EnterAimMode()
    {
        InventorySlot slot = _inventory.GetSelectedSlot();
        if (slot.IsEmpty) return;

        _isAiming = true;
        _currentPower = 0.5f;
        _powerIncreasing = true;

        if (trajectoryLine != null)
            trajectoryLine.enabled = true;

        if (powerBar != null)
            powerBar.Show();
    }

    private void ExitAimMode()
    {
        _isAiming = false;

        if (trajectoryLine != null)
            trajectoryLine.enabled = false;

        if (powerBar != null)
            powerBar.Hide();
    }

    private void UpdatePowerOscillation()
    {
        if (_powerIncreasing)
        {
            _currentPower += powerOscillationSpeed * Time.deltaTime;
            if (_currentPower >= 1f)
            {
                _currentPower = 1f;
                _powerIncreasing = false;
            }
        }
        else
        {
            _currentPower -= powerOscillationSpeed * Time.deltaTime;
            if (_currentPower <= 0f)
            {
                _currentPower = 0f;
                _powerIncreasing = true;
            }
        }

        if (powerBar != null)
            powerBar.SetPower(_currentPower);
    }

    private Vector3 GetThrowDirection()
    {
        Vector3 direction;
        if (playerCamera != null)
            direction = playerCamera.forward;
        else if (throwOrigin != null)
            direction = throwOrigin.forward;
        else
            direction = transform.forward;

        if (direction.y < -0.5f)
            direction = new Vector3(direction.x, -0.5f, direction.z).normalized;

        return direction;
    }

    private void UpdateTrajectoryLine()
    {
        if (trajectoryLine == null || throwOrigin == null) return;

        InventorySlot slot = _inventory.GetSelectedSlot();
        if (slot.IsEmpty) return;

        ThrowableProperties props = Item.GetThrowableProperties(slot.itemType);
        float force = Mathf.Lerp(minThrowForce, maxThrowForce, _currentPower) * props.ForceMultiplier;
        Vector3 throwDirection = GetThrowDirection();
        Vector3 velocity = throwDirection * force;

        Vector3[] points = new Vector3[trajectoryPoints];
        Vector3 rightOffset = transform.right * 0.5f;
        Vector3 currentPos = throwOrigin.position + throwDirection * 0.8f + rightOffset;
        Vector3 currentVel = velocity;

        int actualPoints = trajectoryPoints;

        for (int i = 0; i < trajectoryPoints; i++)
        {
            points[i] = currentPos;

            if (i > 0 && Physics.Linecast(points[i - 1], currentPos, out RaycastHit hit, trajectoryCollisionMask))
            {
                points[i] = hit.point;
                actualPoints = i + 1;
                break;
            }

            currentVel += Physics.gravity * trajectoryTimeStep;
            currentPos += currentVel * trajectoryTimeStep;
        }

        trajectoryLine.positionCount = actualPoints;
        for (int i = 0; i < actualPoints; i++)
        {
            trajectoryLine.SetPosition(i, points[i]);
        }
    }

    private void ThrowItem()
    {
        InventorySlot slot = _inventory.GetSelectedSlot();
        if (slot.IsEmpty) return;
        if (GameManager.Instance == null) return;

        ThrowableProperties props = Item.GetThrowableProperties(slot.itemType);
        float force = Mathf.Lerp(minThrowForce, maxThrowForce, _currentPower) * props.ForceMultiplier;

        Vector3 throwDirection = GetThrowDirection();
        Vector3 rightOffset = transform.right * 0.5f;
        Vector3 spawnPos = throwOrigin != null ? throwOrigin.position + throwDirection * 0.8f + rightOffset : transform.position + Vector3.up;

        GameObject thrown = GameManager.Instance.SpawnItem(slot.itemType, spawnPos, Quaternion.identity);
        if (thrown == null) return;

        Rigidbody rb = thrown.GetComponent<Rigidbody>();
        if (rb == null)
            rb = thrown.AddComponent<Rigidbody>();

        rb.mass = props.Weight;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.AddForce(throwDirection * force, ForceMode.Impulse);

        ThrownObject thrownObj = thrown.GetComponent<ThrownObject>();
        if (thrownObj == null)
            thrownObj = thrown.AddComponent<ThrownObject>();
        thrownObj.Initialize(props, impactSound, glassBreakSound, slot.itemType.ToString());

        _inventory.slots[_inventory.SelectedSlotIndex].amount--;
        if (_inventory.slots[_inventory.SelectedSlotIndex].amount <= 0)
            _inventory.slots[_inventory.SelectedSlotIndex] = InventorySlot.Empty;

        _inventory.LoadInventory();

        if (audioSource != null && throwSound != null)
            audioSource.PlayOneShot(throwSound);
    }

}
