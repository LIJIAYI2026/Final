using UnityEngine;

public class ItemController : MonoBehaviour
{
    public Camera inspectionCamera;
    public StartSortingButton sortingFlow;
    public GameObject correctPanel;
    public AudioSource audioSource;
    public AudioClip wrongSound;

    private GameObject selectedItem;

    void Start()
    {
        correctPanel.SetActive(false);
    }

    void Update()
    {
        // 提示框打开时，先等玩家选 Yes 或 No。
        if (correctPanel.activeSelf)
            return;

#if ENABLE_INPUT_SYSTEM
        var mouse = UnityEngine.InputSystem.Mouse.current;
        if (mouse == null || !mouse.leftButton.wasPressedThisFrame)
            return;

        Vector2 mousePosition = mouse.position.ReadValue();
#else
        if (!Input.GetMouseButtonDown(0))
            return;

        Vector2 mousePosition = Input.mousePosition;
#endif

        Ray ray = inspectionCamera.ScreenPointToRay(mousePosition);
        if (!Physics.Raycast(ray, out RaycastHit hit))
            return;

        GameObject item = hit.collider.gameObject;
        if (item.layer != LayerMask.NameToLayer("Clickable"))
            return;

        if (item.CompareTag("Prohibited"))
        {
            selectedItem = item;
            correctPanel.SetActive(true);
        }
        else if (audioSource != null && wrongSound != null)
        {
            audioSource.PlayOneShot(wrongSound);
        }
    }

    public void ConfirmYes()
    {
        if (selectedItem != null)
        {
            if (sortingFlow != null)
                sortingFlow.ConfirmFound(selectedItem);
            else
                selectedItem.SetActive(false);
        }

        ClosePanel();
    }

    public void ConfirmNo()
    {
        ClosePanel();
    }

    void ClosePanel()
    {
        selectedItem = null;
        correctPanel.SetActive(false);
    }
}