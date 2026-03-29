using UnityEngine;

public class DynamicCamera : MonoBehaviour
{
    public Transform target;

    public Vector3 _offset = new(0f, -0.5f, -3f);
    private float _smoothSpeed = 5f;

    void Start()
    {
        LoadConfig();
    }

    private void LoadConfig()
    {
        var config = GameManager.Instance?.gameConfig;
        if (config?.cameraConfig == null) return;

        _offset = config.cameraConfig.offset;
        _smoothSpeed = config.cameraConfig.smoothSpeed;
    }

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition = target.position + target.TransformDirection(_offset);
        Vector3 direction = desiredPosition - target.position;
        float distance = direction.magnitude;

        RaycastHit hit;
        if (Physics.Raycast(target.position, direction.normalized, out hit, distance, LayerMask.GetMask("Props")))
        {
            desiredPosition = hit.point - direction.normalized * 0.2f;
        }

        transform.position = Vector3.Lerp(transform.position, desiredPosition, _smoothSpeed * Time.deltaTime);
        transform.LookAt(target.position + Vector3.up * 1f);
    }
}
