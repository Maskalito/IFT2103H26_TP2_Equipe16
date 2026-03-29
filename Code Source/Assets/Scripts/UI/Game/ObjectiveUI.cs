using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ObjectiveUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI objectiveText;
    [SerializeField] private Image completedIcon;
    [SerializeField] private float showCompletedDuration = 3f;

    private float _completedTimer;
    private bool _showingCompleted;

    void Start()
    {
        if (ObjectiveSystem.Instance != null)
        {
            ObjectiveSystem.Instance.OnObjectiveStarted += OnObjectiveStarted;
            ObjectiveSystem.Instance.OnObjectiveCompleted += OnObjectiveCompleted;
            ObjectiveSystem.Instance.OnAllCompleted += OnAllCompleted;

            if (ObjectiveSystem.Instance.Current != null)
                UpdateDisplay(ObjectiveSystem.Instance.Current);
        }

        if (completedIcon != null)
            completedIcon.enabled = false;
    }

    void OnDestroy()
    {
        if (ObjectiveSystem.Instance != null)
        {
            ObjectiveSystem.Instance.OnObjectiveStarted -= OnObjectiveStarted;
            ObjectiveSystem.Instance.OnObjectiveCompleted -= OnObjectiveCompleted;
            ObjectiveSystem.Instance.OnAllCompleted -= OnAllCompleted;
        }
    }

    void Update()
    {
        if (_showingCompleted)
        {
            _completedTimer -= Time.deltaTime;
            if (_completedTimer <= 0)
            {
                _showingCompleted = false;
                if (completedIcon != null)
                    completedIcon.enabled = false;
            }
        }
    }

    private void OnObjectiveStarted(Objective obj)
    {
        UpdateDisplay(obj);
    }

    private void OnObjectiveCompleted(Objective obj)
    {
        if (completedIcon != null)
        {
            completedIcon.enabled = true;
            _showingCompleted = true;
            _completedTimer = showCompletedDuration;
        }
    }

    private void OnAllCompleted()
    {
        if (objectiveText != null)
            objectiveText.text = "Leave the area ! Go to your car !";
    }

    private void UpdateDisplay(Objective obj)
    {
        if (objectiveText != null)
            objectiveText.text = obj.description;
    }
}
