using UnityEngine;

public class StartSortingButton : MonoBehaviour
{
    public Transform bagView;
    public Transform sortView;
    public GameObject sortingUI;
    public ItemController inspection;

    void Start()
    {
        Camera.main.transform.SetPositionAndRotation(
            bagView.position, bagView.rotation);
    }

    public void GoToSorting()
    {
        Camera.main.transform.SetPositionAndRotation(
            sortView.position, sortView.rotation);

        inspection.enabled = false;
        inspection.correctPanel.SetActive(false);
        sortingUI.SetActive(true);
        gameObject.SetActive(false);
    }
}

