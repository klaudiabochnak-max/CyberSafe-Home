using UnityEngine;

public class WarningIconMover : MonoBehaviour
{
    public float amplitude = 0.25f;     // how high it moves
    public float frequency = 2f;        // how fast it moves
    public float rotateSpeed = 40f;     // slow rotation

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        // Up and down floating
        float newY = startPosition.y + Mathf.Sin(Time.time * frequency) * amplitude;
        transform.position = new Vector3(startPosition.x, newY, startPosition.z);

        // Slow rotation
        transform.Rotate(Vector3.up * rotateSpeed * Time.deltaTime);
    }
}