
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameCompleteController : MonoBehaviour
{
    public GameObject completePanel;
    public int requiredItems = 14;
    public GameObject sortingUI;

    private bool gameFinished;
    private int lastCount = -1;

    void Start()
    {
        completePanel.SetActive(false);
    }

    void Update()
    {
        if (gameFinished || GlobalExitController.IsExitOpen)
            return;

        SortItemDrag[] items = FindObjectsByType<SortItemDrag>(
            FindObjectsInactive.Include,
            FindObjectsSortMode.None);

        int completed = 0;

        foreach (SortItemDrag item in items)
        {
            if (item.IsPlaced)
            {
                completed++;
            }
        }

        if (completed != lastCount)
        {
            lastCount = completed;

            Debug.Log("Sorting progress: " +
                completed + "/" + requiredItems);
        }

        if (completed >= requiredItems)
        {
            gameFinished = true;

            if (sortingUI != null)
                sortingUI.SetActive(false);

            completePanel.SetActive(true);

            Debug.Log("Mission Complete!");
        }
    }

    public void PlayAgain()
    {
        if (GlobalExitController.IsExitOpen)
            return;

        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name);
    }
}
