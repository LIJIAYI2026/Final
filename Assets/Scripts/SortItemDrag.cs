using UnityEngine;
using UnityEngine.InputSystem;

public class SortItemDrag : MonoBehaviour
{
    private Camera sortCamera;
    public BoxCollider correctArea;
    public AudioClip wrongSound;

    private bool dragging;
    private bool placed;
    public bool IsPlaced => placed;
    private Vector3 startPosition;
    private Vector3 grabOffset;
    private Plane dragPlane;
    private float heightAboveBottom;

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
            Physics.SyncTransforms();

            Collider itemCollider = GetComponent<Collider>();

            if (itemCollider != null)
            {
                Bounds itemBounds = itemCollider.bounds;
                Bounds areaBounds = correctArea.bounds;

                Vector3 offset = transform.position - itemBounds.center;

                float minX = areaBounds.min.x + itemBounds.extents.x;
                float maxX = areaBounds.max.x - itemBounds.extents.x;

                float minZ = areaBounds.min.z + itemBounds.extents.z;
                float maxZ = areaBounds.max.z - itemBounds.extents.z;

                float targetX = minX <= maxX
                    ? Mathf.Clamp(dropPoint.x, minX, maxX)
                    : areaBounds.center.x;

                float targetZ = minZ <= maxZ
                    ? Mathf.Clamp(dropPoint.z, minZ, maxZ)
                    : areaBounds.center.z;

                transform.position = new Vector3(
                    targetX + offset.x,
                    areaBounds.min.y + itemBounds.extents.y + offset.y,
                    targetZ + offset.z
                );
            }
            else
            {
                transform.position = new Vector3(
                    dropPoint.x,
                    correctArea.bounds.min.y + heightAboveBottom,
                    dropPoint.z
                );
            }

            placed = true;
        }

        else
        {
            transform.position = startPosition;

            // It only beeps when you put the wrong item in the basket.
            if (chosenArea != null && wrongSound != null)
            {
                AudioSource.PlayClipAtPoint(wrongSound, sortCamera.transform.position);
            }
        }
    }
}
