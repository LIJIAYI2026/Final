using UnityEngine;
using UnityEngine.InputSystem;

public class SortItemDrag : MonoBehaviour
{
    private Camera sortCamera;
    void Awake()
    {
        sortCamera = Camera.main;
    }
    public BoxCollider correctArea;
    public AudioClip wrongSound;

    private bool dragging;
    private bool placed;
    private Vector3 startPosition;
    private Vector3 grabOffset;
    private Plane dragPlane;
    private float heightAboveBottom;

    void Update()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null || sortCamera == null || correctArea == null || placed)
            return;

        Ray ray = sortCamera.ScreenPointToRay(mouse.position.ReadValue());

        if (mouse.leftButton.wasPressedThisFrame)
            StartDrag(ray);

        if (!dragging)
            return;

        if (mouse.leftButton.wasReleasedThisFrame)
        {
            dragging = false;
            Drop(ray);
        }
        else if (dragPlane.Raycast(ray, out float distance))
        {
            transform.position = ray.GetPoint(distance) + grabOffset;
        }
    }

    void StartDrag(Ray ray)
    {
        if (!Physics.Raycast(ray, out RaycastHit hit, 100f,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            return;

        if (hit.collider.GetComponentInParent<SortItemDrag>() != this)
            return;

        startPosition = transform.position;
        dragPlane = new Plane(Vector3.up, startPosition);

        if (!dragPlane.Raycast(ray, out float distance))
            return;

        grabOffset = startPosition - ray.GetPoint(distance);
        heightAboveBottom = startPosition.y - hit.collider.bounds.min.y;
        dragging = true;
    }

    void Drop(Ray ray)
    {
        RaycastHit[] hits = Physics.RaycastAll(ray, 100f,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide);

        Collider chosenArea = null;
        Vector3 dropPoint = Vector3.zero;
        float closestDistance = 100f;

        foreach (RaycastHit hit in hits)
        {
            if (hit.collider.CompareTag("SortDropArea") &&
                hit.distance < closestDistance)
            {
                chosenArea = hit.collider;
                dropPoint = hit.point;
                closestDistance = hit.distance;
            }
        }

        if (chosenArea == correctArea)
        {
            float floorY = correctArea.bounds.min.y;
            transform.position = new Vector3(
                dropPoint.x, floorY + heightAboveBottom, dropPoint.z);
            placed = true;
        }
        else
        {
            transform.position = startPosition;

            // 只有放进了错误的筐才响。
            if (chosenArea != null && wrongSound != null)
            {
                AudioSource.PlayClipAtPoint(wrongSound, sortCamera.transform.position);
            }
        }
    }
}
