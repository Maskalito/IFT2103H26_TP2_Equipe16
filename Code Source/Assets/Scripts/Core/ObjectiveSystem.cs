using System;
using System.Collections;
using UnityEngine;

public class ObjectiveSystem : MonoBehaviour
{
    public static ObjectiveSystem Instance { get; private set; }

    [SerializeField] private float delayBeforeNext = 3f;

    private Objective[] _objectives;
    private int _currentIndex;
    private bool _waitingForNext;

    private bool _foundOreDispenser;
    private bool _foundSmeltingMachine;

    public Objective Current => _currentIndex < _objectives.Length ? _objectives[_currentIndex] : null;
    public bool AllCompleted => _currentIndex >= _objectives.Length;
    public int CompletedCount { get; private set; }
    public int TotalCount => _objectives.Length;

    public event Action<Objective> OnObjectiveStarted;
    public event Action<Objective> OnObjectiveCompleted;
    public event Action<MachineType> OnMachineFound;
    public event Action OnAllCompleted;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;

        _objectives = new Objective[]
        {
            new(ObjectiveId.EnterFactory, "Enter the factory"),
            new(ObjectiveId.FindMachines, "Find the machines (0/2)"),
            new(ObjectiveId.CollectGold, "Create and collect gold bars"),
            new(ObjectiveId.Escape, "Exit the building !!! Or make more gold...")
        };
    }

    void Start()
    {
        if (_objectives.Length > 0)
            OnObjectiveStarted?.Invoke(Current);
    }

    public void RegisterMachineFound(MachineType type)
    {
        if (!IsCurrentObjective(ObjectiveId.FindMachines)) return;

        if (type == MachineType.OreDispenser && !_foundOreDispenser)
        {
            _foundOreDispenser = true;
            OnMachineFound?.Invoke(type);
        }
        else if (type == MachineType.SmeltingMachine && !_foundSmeltingMachine)
        {
            _foundSmeltingMachine = true;
            OnMachineFound?.Invoke(type);
        }

        UpdateFindMachinesDescription();

        if (_foundOreDispenser && _foundSmeltingMachine)
            CompleteObjective(ObjectiveId.FindMachines);
    }

    private void UpdateFindMachinesDescription()
    {
        int count = (_foundOreDispenser ? 1 : 0) + (_foundSmeltingMachine ? 1 : 0);
        if (Current != null && Current.id == ObjectiveId.FindMachines)
        {
            Current.description = $"Find the machines ({count}/2)";
            OnObjectiveStarted?.Invoke(Current);
        }
    }

    public void CompleteObjective(ObjectiveId id)
    {
        if (AllCompleted || _waitingForNext) return;
        if (Current == null || Current.id != id) return;

        Current.isCompleted = true;
        CompletedCount++;
        OnObjectiveCompleted?.Invoke(Current);

        StartCoroutine(NextObjectiveAfterDelay());
    }

    private IEnumerator NextObjectiveAfterDelay()
    {
        _waitingForNext = true;
        yield return new WaitForSeconds(delayBeforeNext);
        _waitingForNext = false;

        _currentIndex++;

        if (AllCompleted)
            OnAllCompleted?.Invoke();
        else
            OnObjectiveStarted?.Invoke(Current);
    }

    public bool IsCurrentObjective(ObjectiveId id)
    {
        return Current != null && Current.id == id && !_waitingForNext;
    }
}

[Serializable]
public class Objective
{
    public ObjectiveId id;
    public string description;
    public bool isCompleted;

    public Objective(ObjectiveId id, string description)
    {
        this.id = id;
        this.description = description;
        this.isCompleted = false;
    }
}
