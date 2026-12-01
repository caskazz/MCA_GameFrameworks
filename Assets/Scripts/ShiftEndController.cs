using UnityEngine;
using UnityEngine.UIElements;

public class ShiftEndController : MonoBehaviour
{
    [SerializeField] private string gameOverOverlayName = "GameOverOverlay";
    [SerializeField] private string endShiftOverlayName = "EndShiftOverlay";
    [SerializeField] private string retryButtonName = "RetryButton";
    [SerializeField] private string nextShiftButtonName = "EndShiftButton";

    private VisualElement gameOverOverlay;
    private VisualElement endShiftOverlay;
    private bool gameEnded;

    private void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        gameOverOverlay = root.Q<VisualElement>(gameOverOverlayName);
        endShiftOverlay = root.Q<VisualElement>(endShiftOverlayName);

        if (gameOverOverlay != null) gameOverOverlay.style.display = DisplayStyle.None;
        if (endShiftOverlay != null) endShiftOverlay.style.display = DisplayStyle.None;

        var retryBtn = root.Q<Button>(retryButtonName);
        var nextBtn = root.Q<Button>(nextShiftButtonName);

        if (retryBtn != null) retryBtn.clicked += RestartCurrentScene;
        if (nextBtn != null) nextBtn.clicked += RestartCurrentScene;
    }

    public void ShowGameOver()
    {
        if (gameEnded) return;
        gameEnded = true;
        Time.timeScale = 0f;
        if (gameOverOverlay != null) gameOverOverlay.style.display = DisplayStyle.Flex;
        UnlockCursor();
    }

    public void ShowEndShift()
    {
        if (gameEnded) return;
        gameEnded = true;
        Time.timeScale = 0f;
        if (endShiftOverlay != null) endShiftOverlay.style.display = DisplayStyle.Flex;
        UnlockCursor();
    }

    private void RestartCurrentScene()
    {
        Time.timeScale = 1f;
        var activeScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        UnityEngine.SceneManagement.SceneManager.LoadScene(activeScene.buildIndex);
    }

    private void UnlockCursor()
    {
        UnityEngine.Cursor.lockState = CursorLockMode.None;
        UnityEngine.Cursor.visible = true;
    }
}