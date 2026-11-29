using UnityEngine;
using UnityEngine.InputSystem;

public class SuitcaseShake : MonoBehaviour
{
    public float shakeDistance = 0.07f;
    public float shakeSpeed = 25f;

    private Rigidbody box;
    private Vector3 startPosition;
    private float shakeTime;

    void Start()
    {
        box = GetComponent<Rigidbody>();
        startPosition = box.position;
    }

    void FixedUpdate()
    {
        if (Keyboard.current != null && Keyboard.current.spaceKey.isPressed)
        {
            shakeTime += Time.fixedDeltaTime;
            float offset = Mathf.Sin(shakeTime * shakeSpeed) * shakeDistance;
            box.MovePosition(startPosition + transform.right * offset);
        }
        else
        {
            shakeTime = 0f;
            box.MovePosition(Vector3.MoveTowards(
                box.position, startPosition, Time.fixedDeltaTime));
        }
    }
}