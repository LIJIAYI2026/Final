
using UnityEngine;
using UnityEngine.UI;

public class GlobalExitController : MonoBehaviour
{
    [Header("UI")]
    public GameObject exitConfirmation;
    public GameObject exitButton;
    public GameObject prohibitedPanel;

    public static bool IsExitOpen { get; private set; }

    private float previousTimeScale = 1f;
    private bool wasProhibitedPanelOpen;

    private void Awake()
    {
        IsExitOpen = false;

        SetUILayer(exitButton, 30000);
        SetUILayer(exitConfirmation, 30001);

        if (exitConfirmation != null)
            exitConfirmation.SetActive(false);
    }

    private void SetUILayer(GameObject ui, int order)
    {
        if (ui == null)
            return;

        Canvas canvas = ui.GetComponent<Canvas>();

        if (canvas == null)
            canvas = ui.AddComponent<Canvas>();

        canvas.overrideSorting = true;
        canvas.sortingOrder = order;

        if (ui.GetComponent<GraphicRaycaster>() == null)
            ui.AddComponent<GraphicRaycaster>();
    }

    public void OpenExitConfirmation()
    {
        if (IsExitOpen || exitConfirmation == null)
            return;

        previousTimeScale = Time.timeScale;

        IsExitOpen = true;
        Time.timeScale = 0f;

        // Save the previous panel state.
        wasProhibitedPanelOpen =
            prohibitedPanel != null &&
            prohibitedPanel.activeSelf;

        // Hide the prohibited item panel.
        if (wasProhibitedPanelOpen)
            prohibitedPanel.SetActive(false);

        exitConfirmation.SetActive(true);
    }

    public void CancelExit()
    {
        if (!IsExitOpen)
            return;

        exitConfirmation.SetActive(false);

        // Restore the previous panel.
        if (wasProhibitedPanelOpen &&
            prohibitedPanel != null)
        {
            prohibitedPanel.SetActive(true);
        }

        wasProhibitedPanelOpen = false;

        IsExitOpen = false;
        Time.timeScale = previousTimeScale;
    }

    public void ConfirmExit()
    {
        IsExitOpen = false;
        Time.timeScale = 1f;

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void OnDestroy()
    {
        if (IsExitOpen)
        {
            IsExitOpen = false;
            Time.timeScale = previousTimeScale;
        }
    }
}
