using UnityEngine;
using UnityEngine.InputSystem;

public class SortItemDrag : MonoBehaviour
{
    public BoxCollider correctArea;
    public AudioClip wrongSound;

    private const float RayDistance = 100f;
    private Camera sortCamera;
    private bool dragging;
    private bool placed;
    private Vector3 startPosition;
    private Vector3 grabOffset;
    private Plane dragPlane;
    private float heightAboveBottom;

    public bool IsPlaced
    {
        get { return placed; }
    }

    void Update()
    {
        sortCamera = Camera.main;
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
        if (!Physics.Raycast(ray, out RaycastHit hit, RayDistance,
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
        RaycastHit[] hits = Physics.RaycastAll(ray, RayDistance,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide);

        Collider chosenArea = null;
        Vector3 dropPoint = Vector3.zero;
        float closestDistance = RayDistance;

        foreach (RaycastHit hit in hits)
        {
            if (hit.collider.CompareTag("SortDropArea") && hit.distance < closestDistance)
            {
                chosenArea = hit.collider;
                dropPoint = hit.point;
                closestDistance = hit.distance;
            }
        }

        if (chosenArea == correctArea)
        {
            PlaceInArea(dropPoint);
            placed = true;
            return;
        }

        transform.position = startPosition;

        if (chosenArea != null && wrongSound != null)
            AudioSource.PlayClipAtPoint(wrongSound, sortCamera.transform.position);
    }

    private void PlaceInArea(Vector3 dropPoint)
    {
        Physics.SyncTransforms();
        Collider itemCollider = GetComponent<Collider>();

        if (itemCollider == null)
        {
            float y = correctArea.bounds.min.y + heightAboveBottom;
            transform.position = new Vector3(dropPoint.x, y, dropPoint.z);
            return;
        }

        Bounds itemBounds = itemCollider.bounds;
        Bounds areaBounds = correctArea.bounds;
        Vector3 pivotOffset = transform.position - itemBounds.center;

        float minX = areaBounds.min.x + itemBounds.extents.x;
        float maxX = areaBounds.max.x - itemBounds.extents.x;
        float minZ = areaBounds.min.z + itemBounds.extents.z;
        float maxZ = areaBounds.max.z - itemBounds.extents.z;

        float x = areaBounds.center.x;
        if (minX <= maxX)
            x = Mathf.Clamp(dropPoint.x, minX, maxX);

        float z = areaBounds.center.z;
        if (minZ <= maxZ)
            z = Mathf.Clamp(dropPoint.z, minZ, maxZ);

        float targetY = areaBounds.min.y + itemBounds.extents.y;
        transform.position = new Vector3(
            x + pivotOffset.x,
            targetY + pivotOffset.y,
            z + pivotOffset.z
        );
    }
}