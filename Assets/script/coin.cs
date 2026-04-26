using UnityEngine;

public class coin : MonoBehaviour
{
    public float rotationSpeed = 180f;        // Vitesse de rotation
    public float bounceHeight = 0.75f;        // Hauteur du rebond
    public float bounceSpeed = 2f;            // Vitesse du rebond

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        // Rotation 
        transform.eulerAngles += new Vector3(0, rotationSpeed * Time.deltaTime, 0);

        // Rebond 
        float newY = startPosition.y + Mathf.Sin(Time.time * bounceSpeed) * bounceHeight;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }
}
