using UnityEngine;

public class GoldMachineInput : MonoBehaviour
{
    private GoldMachineSystem _parentMachine;

    void Start()
    {
        _parentMachine = GetComponentInParent<GoldMachineSystem>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (_parentMachine != null && other.gameObject.layer == LayerMask.NameToLayer("Ores"))
        {
            _parentMachine.AddMineral(other.gameObject);
        }
    }
}
