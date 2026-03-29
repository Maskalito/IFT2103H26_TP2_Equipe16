using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput))]
public class PlayerSystem : MonoBehaviour
{
    [Header("References")]
    public Transform focusEntity;
    public Transform playerCamera;
    public LayerMask pickUpLayerMask;

    [Header("Sound")]
    [SerializeField] private AudioSource source;
    [SerializeField] private AudioClip[] footsSteps;
    [SerializeField] private AudioClip landingJump;
    [SerializeField] private AudioClip shoutSound;
    [SerializeField] private AudioClip danceSound;
    [SerializeField] private AudioClip pickupSound;
    [SerializeField] private float walkStepInterval = 0.5f;
    [SerializeField] private float sprintStepInterval = 0.3f;
    [SerializeField] private float crouchStepInterval = 0.845f;

    private bool _wasGrounded = false;

    private FootstepAudioHelper _footstepHelper;

    private float _speed = 1.8f;
    private float _sfxVolumeMultiplier = 1f;
    private float _crouchSpeedMultiplier = 0.5f;
    private float _sprintSpeedMultiplier = 2.2f;
    private float _jumpForce = 5f;
    private float _groundCheckDistance = 0.1f;
    private float _minVerticalAngle = -70f;
    private float _maxVerticalAngle = 70f;
    private float _pickUpRange = 8f;
    private float _pickUpRadius = 0.5f;

    private float _walkVolume = 1f;
    private float _sprintVolume = 1.2f;
    private float _crouchVolume = 0.5f;
    private float _landingVolume = 1.5f;
    private float _shoutVolume = 1.5f;
    private float _danceVolume = 1f;

    private Inventory _inventory;
    private Animator _animator;
    private Rigidbody _rigidbody;
    private PlayerInput _playerInput;
    private NoiseSystem _noiseSystem;
    private ThrowingSystem _throwingSystem;
    private int _playerIndex;
    private float _currentRotationX;
    private float _footstepTimer;

    private Vector2 _moveInput;
    private Vector2 _lookInput;

    private InputAction _sprintAction;
    private InputAction _crouchAction;
    private InputAction _danceAction;
    private InputAction _shoutAction;

    private bool _isSprinting => _sprintAction != null && _sprintAction.IsPressed();
    private bool _isCrouching => _crouchAction != null && _crouchAction.IsPressed();
    private bool IsEmoting => _noiseSystem != null && _noiseSystem.IsEmoting;
    private bool IsAiming => _throwingSystem != null && _throwingSystem.IsAiming;

    private const string WALK = "Walk";
    private const string IDLE = "Idle";
    private const string JUMP = "Jump";
    private const string SPRINT = "Sprint";
    private const string CROUCH = "Crouch";
    private const string DANCE = "Dance";
    private const string SHOUT = "Shout";

    void Start()
    {
        _animator = GetComponent<Animator>();
        _rigidbody = GetComponent<Rigidbody>();
        _inventory = GetComponent<Inventory>();
        _playerInput = GetComponent<PlayerInput>();
        _noiseSystem = GetComponent<NoiseSystem>();
        _throwingSystem = GetComponent<ThrowingSystem>();
        _playerIndex = _playerInput.playerIndex;

        LoadConfig();

        if (InputManager.Instance != null)
            InputManager.Instance.RegisterPlayer(_playerIndex, _playerInput);

        if (PlayerManager.Instance != null)
            PlayerManager.Instance.RegisterPlayer(transform, _inventory);

        _footstepHelper = new FootstepAudioHelper(source, footsSteps);

        if (AudioManager.Instance != null)
            _sfxVolumeMultiplier = AudioManager.Instance.SFXVolume;
        AudioManager.OnSFXVolumeChanged += OnSFXVolumeChanged;

        _sprintAction = _playerInput.actions.FindAction("Sprint");
        _crouchAction = _playerInput.actions.FindAction("Crouch");
        _danceAction = _playerInput.actions.FindAction("Dance");
        _shoutAction = _playerInput.actions.FindAction("Shout");

        if (_danceAction != null)
            _danceAction.performed += _ => OnDance();

        if (_shoutAction != null)
            _shoutAction.performed += _ => OnShout();

        _animator.SetBool(IDLE, true);
        _animator.SetBool(JUMP, false);

        if (_playerInput.currentControlScheme == "Keyboard&Mouse")
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    private void LoadConfig()
    {
        var config = GameManager.Instance?.gameConfig;
        if (config?.playerMovement == null) return;

        var pm = config.playerMovement;
        _speed = pm.baseSpeed;
        _crouchSpeedMultiplier = pm.crouchMultiplier;
        _sprintSpeedMultiplier = pm.sprintMultiplier;
        _jumpForce = pm.jumpForce;
        _pickUpRange = pm.pickUpRange;
        _pickUpRadius = pm.pickUpRadius;
        walkStepInterval = pm.walkStepInterval;
        sprintStepInterval = pm.sprintStepInterval;
        crouchStepInterval = pm.crouchStepInterval;

        if (config.cameraConfig != null)
        {
            _minVerticalAngle = config.cameraConfig.minVerticalAngle;
            _maxVerticalAngle = config.cameraConfig.maxVerticalAngle;
        }

        if (config.audioVolumes != null)
        {
            var av = config.audioVolumes;
            _walkVolume = av.walkFootstep;
            _sprintVolume = av.sprintFootstep;
            _crouchVolume = av.crouchFootstep;
            _landingVolume = av.landing;
            _shoutVolume = av.shout;
            _danceVolume = av.dance;
        }
    }

    void Update()
    {
        if (PauseMenuController.IsPaused) return;
        HandleLocomotion();
        HandleCameraRotation();
    }


    public void OnMove(InputValue value)
    {
        Vector2 raw = value.Get<Vector2>();
        _moveInput = InputManager.Instance != null
            ? InputManager.Instance.ProcessMove(_playerIndex, raw)
            : raw;
    }

    public void OnLook(InputValue value) => _lookInput = value.Get<Vector2>();

    public void OnShout()
    {
        if (IsEmoting) return;
        if (_noiseSystem == null) return;
        _noiseSystem.Shout();
        _animator.SetBool(WALK, false);
        _animator.SetBool(SPRINT, false);
        _animator.SetBool(IDLE, false);
        _animator.SetTrigger(SHOUT);
        if (shoutSound != null)
        {
            source.volume = _shoutVolume * _sfxVolumeMultiplier;
            source.PlayOneShot(shoutSound);
        }
    }

    public void OnDance()
    {
        if (IsEmoting) return;
        if (_noiseSystem == null) return;
        _noiseSystem.Dance();
        _animator.SetBool(WALK, false);
        _animator.SetBool(SPRINT, false);
        _animator.SetBool(IDLE, false);
        _animator.SetTrigger(DANCE);
        if (danceSound != null)
        {
            source.volume = _danceVolume * _sfxVolumeMultiplier;
            source.PlayOneShot(danceSound);
        }
    }

    public void OnJump()
    {
        if (IsEmoting) return;
        bool isGrounded = Physics.Raycast(transform.position, Vector3.down, _groundCheckDistance);
        if (isGrounded)
            _rigidbody.AddForce(Vector3.up * _jumpForce, ForceMode.Impulse);
    }

    public void OnPickUp()
    {
        if (IsEmoting) return;
        if (playerCamera == null) return;

        if (Physics.SphereCast(playerCamera.position, _pickUpRadius, playerCamera.forward,
            out RaycastHit hit, _pickUpRange, pickUpLayerMask))
        {
            GameObject hitObject = hit.collider.gameObject;

            if (ItemLayerMapping.TryGetItemType(hitObject, out ItemType itemType))
            {
                _inventory.AddItem(itemType);
                Destroy(hitObject);

                if (pickupSound != null)
                    source.PlayOneShot(pickupSound);
            }
            else if (hitObject.IsVehicle())
            {
                TruckStorage truck = hit.collider.GetComponentInParent<TruckStorage>();
                if (truck != null)
                    GameManager.Instance?.EndGame(truck.StoredValue);
            }
        }
    }

    public void OnDrop()
    {
        if (IsEmoting) return;
        if (_throwingSystem != null) return;
        _inventory.DropSelectedItem();
    }

    public void OnSelectSlot1() { if (!IsEmoting) _inventory.SelectSlot(0); }
    public void OnSelectSlot2() { if (!IsEmoting) _inventory.SelectSlot(1); }
    public void OnSelectSlot3() { if (!IsEmoting) _inventory.SelectSlot(2); }

    public void OnScrollSlots(InputValue value)
    {
        if (IsEmoting) return;
        float scroll = value.Get<float>();
        if (scroll > 0f)
            _inventory.SelectSlot((_inventory.SelectedSlotIndex - 1 + 3) % 3);
        else if (scroll < 0f)
            _inventory.SelectSlot((_inventory.SelectedSlotIndex + 1) % 3);
    }

    private void HandleLocomotion()
    {
        if (IsEmoting) return;

        Vector3 moveDirection = new Vector3(_moveInput.x, 0f, _moveInput.y);
        bool isMoving = moveDirection.sqrMagnitude > 0.01f;
        bool isGrounded = Physics.Raycast(transform.position, Vector3.down, _groundCheckDistance);

        float currentSpeed = _speed;
        if (_isCrouching || IsAiming)
            currentSpeed *= _crouchSpeedMultiplier;
        else if (_isSprinting && isMoving)
            currentSpeed *= _sprintSpeedMultiplier;

        if (isMoving)
            transform.Translate(moveDirection.normalized * currentSpeed * Time.deltaTime);

        UpdateAnimationState(isMoving);

        if (_noiseSystem != null)
            _noiseSystem.UpdateState(isMoving, _isCrouching, _isSprinting, isGrounded);
    }

    private void UpdateAnimationState(bool isMoving)
    {
        bool isGrounded = Physics.Raycast(transform.position, Vector3.down, _groundCheckDistance);

        if (!isGrounded)
        {
            _animator.SetBool(WALK, false);
            _animator.SetBool(SPRINT, false);
            _animator.SetBool(IDLE, false);
            _animator.SetBool(JUMP, true);
            _wasGrounded = true;
            return;
        }

        if (_wasGrounded)
        {
            source.volume = _landingVolume * _sfxVolumeMultiplier;
            source.PlayOneShot(landingJump);
            _wasGrounded = false;
        }

        _animator.SetBool(CROUCH, _isCrouching);

        if (isMoving)
        {
            bool shouldSprint = _isSprinting && !_isCrouching;
            _animator.SetBool(WALK, !_isSprinting && !_isCrouching);
            _animator.SetBool(SPRINT, shouldSprint);
            _animator.SetBool(IDLE, false);
            _animator.SetBool(JUMP, false);

            float interval = _isCrouching ? crouchStepInterval : (_isSprinting ? sprintStepInterval : walkStepInterval);
            float volume = _isCrouching ? _crouchVolume : (_isSprinting ? _sprintVolume : _walkVolume);
            _footstepHelper?.Update(Time.deltaTime, true, interval, volume);
            _footstepTimer -= Time.deltaTime;
            if (_footstepTimer <= 0f)
            {
                if (_isCrouching) source.volume = 0.5f * _sfxVolumeMultiplier;
                else if (_isSprinting) source.volume = 1.2f * _sfxVolumeMultiplier;
                else source.volume = 1f * _sfxVolumeMultiplier;

                _footstepTimer = interval;

                if (footsSteps.Length > 0)
                {
                    int index = Random.Range(0, footsSteps.Length);
                    source.PlayOneShot(footsSteps[index]);
                }
            }
        }
        else
        {
            _animator.SetBool(WALK, false);
            _animator.SetBool(SPRINT, false);
            _animator.SetBool(IDLE, true);
            _animator.SetBool(JUMP, false);
        }
    }

    private void HandleCameraRotation()
    {
        if (IsEmoting) return;
        if (_lookInput == Vector2.zero) return;

        bool isGamepad = _playerInput.currentControlScheme == "Gamepad";

        Vector2 processed = InputManager.Instance != null
            ? InputManager.Instance.ProcessLook(_playerIndex, _lookInput, isGamepad)
            : _lookInput * (isGamepad ? 4f : 0.15f);

        transform.Rotate(0f, processed.x, 0f);

        _currentRotationX += -processed.y;
        _currentRotationX = Mathf.Clamp(_currentRotationX, _minVerticalAngle, _maxVerticalAngle);

        if (focusEntity != null)
            focusEntity.localRotation = Quaternion.Euler(_currentRotationX, 0f, 0f);
    }

    private void OnSFXVolumeChanged(float volume)
    {
        _sfxVolumeMultiplier = volume;
    }

    private void OnDestroy()
    {
        if (_danceAction != null) _danceAction.performed -= _ => OnDance();
        if (_shoutAction != null) _shoutAction.performed -= _ => OnShout();

        if (PlayerManager.Instance != null)
            PlayerManager.Instance.UnregisterPlayer(transform, _inventory);
        AudioManager.OnSFXVolumeChanged -= OnSFXVolumeChanged;
    }

    private void OnDrawGizmos()
    {
        if (playerCamera == null) return;
        Gizmos.color = Color.red;
        Vector3 endPosition = playerCamera.position + playerCamera.forward * _pickUpRange;
        Gizmos.DrawLine(playerCamera.position, endPosition);
        Gizmos.DrawWireSphere(endPosition, _pickUpRadius);
    }
}
