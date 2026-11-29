using UnityEngine;

public class ItemController : MonoBehaviour
{
    public Camera inspectionCamera;
    public GameObject correctPanel;
    public AudioSource audioSource;
    public AudioClip wrongSound;

    private void Start()
    {
        correctPanel.SetActive(false);
    }

    private void Update()
    {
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
            correctPanel.SetActive(true);
            CancelInvoke(nameof(HideCorrectPanel));
            Invoke(nameof(HideCorrectPanel), 1.5f);
        }
        else
        {
            HideCorrectPanel();
            audioSource.PlayOneShot(wrongSound);
        }
    }
    private void HideCorrectPanel()
    {
        correctPanel.SetActive(false);
    }
}

