using UnityEngine;

public class EnergyCrystalAnimation : MonoBehaviour
{
    public float rotationSpeed = 60f;
    public float floatSpeed = 2f;
    public float floatHeight = 0.2f;

    public float scaleSpeed = 2f;
    public float scaleAmount = 0.15f;

    private Vector3 startPosition;
    private Vector3 startScale;

    private float elapsedTime;

    void Start()
    {
        startPosition = transform.position;
        startScale = transform.localScale;
    }

    void Update()
    {
        elapsedTime += Time.deltaTime;

        // Rotation
        transform.Rotate(
            Vector3.up * rotationSpeed * Time.deltaTime,
            Space.World
        );

        // Translation
        float newY = startPosition.y +
            Mathf.Sin(elapsedTime * floatSpeed) * floatHeight;

        transform.position = new Vector3(
            startPosition.x,
            newY,
            startPosition.z
        );

        // Scaling
        float scaleFactor = 1f +
            Mathf.Sin(elapsedTime * scaleSpeed) * scaleAmount;

        transform.localScale = startScale * scaleFactor;
    }
}