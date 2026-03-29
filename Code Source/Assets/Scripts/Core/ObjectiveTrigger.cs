using UnityEngine;

public class ObjectiveTrigger : MonoBehaviour
{
    [SerializeField] private ObjectiveId objective;
    [SerializeField] private MachineType machineType = MachineType.None;
    [SerializeField] private bool destroyAfterTrigger = true;

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer != LayerMask.NameToLayer("Players")) return;
        if (ObjectiveSystem.Instance == null) return;
        if (!ObjectiveSystem.Instance.IsCurrentObjective(objective)) return;

        if (objective == ObjectiveId.FindMachines && machineType != MachineType.None)
            ObjectiveSystem.Instance.RegisterMachineFound(machineType);
        else
            ObjectiveSystem.Instance.CompleteObjective(objective);

        if (destroyAfterTrigger)
            Destroy(gameObject);
    }
}

public enum ObjectiveId
{
    EnterFactory,
    FindMachines,
    CollectGold,
    Escape
}

public enum MachineType
{
    None,
    OreDispenser,
    SmeltingMachine
}
