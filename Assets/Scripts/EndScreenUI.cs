using UnityEngine;
using UnityEngine.UIElements;

public class EndScreenUI : MonoBehaviour
{
    private VisualElement gameOverOverlay;
    private VisualElement endShiftOverlay;
    private bool triggered;

    private void OnEnable()
    {
        var uiDoc = GetComponent<UIDocument>();
        if (uiDoc == null || uiDoc.rootVisualElement == null) return;

        var root = uiDoc.rootVisualElement;
        gameOverOverlay = root.Q<VisualElement>("GameOverOverlay");
        endShiftOverlay = root.Q<VisualElement>("EndShiftOverlay");

        if (gameOverOverlay != null) gameOverOverlay.style.display = DisplayStyle.None;
        if (endShiftOverlay != null) endShiftOverlay.style.display = DisplayStyle.None;
    }

    public void ShowGameOver()
    {
        if (triggered) return;
        triggered = true;

        if (gameOverOverlay != null)
        {
            gameOverOverlay.style.display = DisplayStyle.Flex;
            gameOverOverlay.BringToFront();
        }
        else
        {
            Debug.LogError("EndScreenUI: Could not find 'GameOverOverlay' in End UI.uxml!");
        }

        Time.timeScale = 0f;
        UnityEngine.Cursor.lockState = CursorLockMode.None;
        UnityEngine.Cursor.visible = true;
    }

    public void ShowEndShift()
    {
        if (triggered) return;
        triggered = true;

        if (endShiftOverlay != null)
        {
            endShiftOverlay.style.display = DisplayStyle.Flex;
            endShiftOverlay.BringToFront();
        }
        else
        {
            Debug.LogError("EndScreenUI: Could not find 'EndShiftOverlay' in End UI.uxml!");
        }

        Time.timeScale = 0f;
        UnityEngine.Cursor.lockState = CursorLockMode.None;
        UnityEngine.Cursor.visible = true;
    }
}