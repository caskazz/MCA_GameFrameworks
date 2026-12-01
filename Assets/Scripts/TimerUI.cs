using UnityEngine;
using UnityEngine.UIElements;

public class TimerUI : MonoBehaviour
{
    [Header("Real & Shift Durations")]
    [SerializeField] private float realDurationInSeconds = 300f; // 5 real minutes
    [SerializeField] private float shiftDurationInHours = 8f;    // 8 simulated shift hours

    [Header("Display")]
    [SerializeField] private string timerLabelName = "TimerLabel";
    [SerializeField] private bool showWholeHoursOnly = true;     // true = "8h", false = "08:00"
    [SerializeField] private ShiftEndController shiftEndController;

    private Label timerLabel;
    private float elapsedRealTime;
    private bool isRunning = true;

    private void OnEnable()
    {
        // Grab the root VisualElement from the UIDocument on this GameObject
        var root = GetComponent<UIDocument>().rootVisualElement;

        // Find the Label by the 'Name' you gave it in UI Builder
        timerLabel = root.Q<Label>(timerLabelName);

        if (timerLabel == null)
        {
            Debug.LogError($"Could not find a Label named '{timerLabelName}' in the UI Document.");
            return;
        }

        elapsedRealTime = 0f;
        UpdateTimerDisplay(shiftDurationInHours);
    }

    private void Update()
    {
        if (!isRunning || timerLabel == null) return;

        elapsedRealTime += Time.deltaTime;
        float progress = Mathf.Clamp01(elapsedRealTime / realDurationInSeconds);
        float remainingShiftHours = shiftDurationInHours * (1f - progress);

        UpdateTimerDisplay(remainingShiftHours);

        if (progress >= 1f)
        {
            isRunning = false;
            OnTimerFinished();
        }
    }

    private void UpdateTimerDisplay(float remainingHours)
    {
        if (showWholeHoursOnly)
        {
            int hoursLeft = Mathf.CeilToInt(remainingHours);
            timerLabel.text = $"{hoursLeft}h";
        }
        else
        {
            float clampedHours = Mathf.Max(0f, remainingHours);
            int hours = Mathf.FloorToInt(clampedHours);
            int minutes = Mathf.FloorToInt((clampedHours - hours) * 60f);
            timerLabel.text = $"{hours:00}:{minutes:00}";
        }
    }

    private void OnTimerFinished()
    {
        Debug.Log("Timer finished!");
        GameUI ui = FindAnyObjectByType<GameUI>();
        if (ui != null)
            ui.ShowEndShift();
        else
            Debug.LogWarning("TimerUI: No GameUI found in scene!");
    }

    // Optional helper methods you can call from other scripts
    public void PauseTimer() => isRunning = false;
    public void ResumeTimer() => isRunning = true;
    public void ResetTimer()
    {
        elapsedRealTime = 0f;
        isRunning = true;
        UpdateTimerDisplay(shiftDurationInHours);
    }
}