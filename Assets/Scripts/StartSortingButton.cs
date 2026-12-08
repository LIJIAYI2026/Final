using System.Collections.Generic;
using UnityEngine;

public class StartSortingButton : MonoBehaviour
{
    [System.Serializable]
    public class LuggageCase
    {
        public GameObject suitcase;
        public GameObject[] prohibitedItems;
    }

    public Transform bagView;
    public Transform sortView;
    public Camera introCamera;
    public ItemController inspection;
    public GameObject nextButton;
    public GameObject sortingUI;
    public LuggageCase[] luggageCases;

    private readonly HashSet<GameObject> foundItems = new HashSet<GameObject>();
    private int openBag = -1;
    private bool sortingReady;

    public bool NeedsInspection(int index)
    {
        return luggageCases[index].suitcase != null;
    }

    public void ShowScan()
    {
        openBag = -1;
        sortingReady = false;
        inspection.enabled = false;
        inspection.correctPanel.SetActive(false);

        foreach (LuggageCase luggage in luggageCases)
        {
            if (luggage.suitcase != null)
                luggage.suitcase.SetActive(false);
        }

        inspection.inspectionCamera.gameObject.SetActive(false);
        introCamera.gameObject.SetActive(true);
        nextButton.SetActive(false);
        gameObject.SetActive(false);
    }

    public void ShowBag(int index)
    {
        openBag = index;
        luggageCases[index].suitcase.SetActive(true);
        MoveToView(bagView);
        inspection.enabled = true;
        UpdateButtons();
    }

    public void ConfirmFound(GameObject clickedItem)
    {
        if (openBag < 0)
            return;

        foreach (GameObject item in luggageCases[openBag].prohibitedItems)
        {
            // The clicked collider may be on the item itself or on one of its children.
            if (item != null && clickedItem.transform.IsChildOf(item.transform))
            {
                foundItems.Add(item);
                item.SetActive(false);
                UpdateButtons();
                return;
            }
        }
    }

    private bool FoundAll(LuggageCase luggage)
    {
        if (luggage.prohibitedItems == null || luggage.prohibitedItems.Length == 0)
            return false;

        foreach (GameObject item in luggage.prohibitedItems)
        {
            if (item == null || !foundItems.Contains(item))
                return false;
        }

        return true;
    }

    private void UpdateButtons()
    {
        bool bagDone = FoundAll(luggageCases[openBag]);
        bool lastXray = openBag == luggageCases.Length - 1;

        nextButton.SetActive(bagDone && !lastXray);

        if (bagDone && lastXray)
            ShowSortingButton();
    }

    public void ShowSortingButton()
    {
        foreach (LuggageCase luggage in luggageCases)
        {
            if (luggage.suitcase != null && !FoundAll(luggage))
                return;
        }

        sortingReady = true;
        gameObject.SetActive(true);
    }

    public void GoToSorting()
    {
        if (!sortingReady)
            return;

        inspection.enabled = false;
        inspection.correctPanel.SetActive(false);
        MoveToView(sortView);
        sortingUI.SetActive(true);
        gameObject.SetActive(false);
    }

    private void MoveToView(Transform view)
    {
        Camera camera = inspection.inspectionCamera;
        introCamera.gameObject.SetActive(false);
        camera.transform.SetPositionAndRotation(view.position, view.rotation);
        camera.gameObject.SetActive(true);
    }
}