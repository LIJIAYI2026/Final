using System.Collections.Generic;
using UnityEngine;

public class StartSortingButton : MonoBehaviour
{
    public Transform bagView;
    public Transform sortView;
    public Camera introCamera;
    public ItemController inspection;
    public GameObject nextButton;
    public GameObject sortingUI;

    public GameObject suitcase1;
    public GameObject suitcase3;
    public GameObject[] suitcase1Items;
    public GameObject[] suitcase3Items;

    private readonly HashSet<GameObject> foundItems = new HashSet<GameObject>();
    private int openBag = -1;

    public void ShowScan()
    {
        openBag = -1;
        inspection.enabled = false;
        inspection.correctPanel.SetActive(false);

        suitcase1.SetActive(false);
        suitcase3.SetActive(false);
        nextButton.SetActive(false);

        inspection.inspectionCamera.gameObject.SetActive(false);
        introCamera.gameObject.SetActive(true);
        gameObject.SetActive(false);
    }

    public void ShowBag(int xrayIndex)
    {
        openBag = xrayIndex;

        suitcase1.SetActive(xrayIndex == 0);
        suitcase3.SetActive(xrayIndex == 2);

        Camera bagCamera = inspection.inspectionCamera;
        introCamera.gameObject.SetActive(false);
        bagCamera.transform.SetPositionAndRotation(
            bagView.position, bagView.rotation);
        bagCamera.gameObject.SetActive(true);

        inspection.enabled = true;
        RefreshButtons();
    }

    public void ConfirmFound(GameObject clickedItem)
    {
        if (openBag != 0 && openBag != 2)
            return;

        GameObject[] items = openBag == 0 ? suitcase1Items : suitcase3Items;

        foreach (GameObject item in items)
        {
            if (item != null && clickedItem.transform.IsChildOf(item.transform))
            {
                foundItems.Add(item);
                item.SetActive(false);
                RefreshButtons();
                return;
            }
        }
    }

    private bool FoundAll(GameObject[] items)
    {
        if (items == null || items.Length == 0)
            return false;

        foreach (GameObject item in items)
        {
            if (item == null || !foundItems.Contains(item))
                return false;
        }

        return true;
    }

    private void RefreshButtons()
    {
        bool suitcase1Done = FoundAll(suitcase1Items);
        bool suitcase3Done = FoundAll(suitcase3Items);

        nextButton.SetActive(openBag == 0 && suitcase1Done);
        gameObject.SetActive(openBag == 2 && suitcase1Done && suitcase3Done);
    }

    public void GoToSorting()
    {
        if (openBag != 2 || !FoundAll(suitcase1Items) || !FoundAll(suitcase3Items))
            return;

        openBag = -1;
        inspection.enabled = false;
        inspection.correctPanel.SetActive(false);

        inspection.inspectionCamera.transform.SetPositionAndRotation(
            sortView.position, sortView.rotation);

        sortingUI.SetActive(true);
        gameObject.SetActive(false);
    }
}