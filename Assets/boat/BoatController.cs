using UnityEngine;

public class BoatController : MonoBehaviour
{
    public float speed = 10f;              // Vitesse de déplacement
    public float turnSpeed = 50f;          // Vitesse de rotation
    public float dragInWater = 1f;         // Résistance de l'eau
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.drag = dragInWater;  // Appliquer une traînée comme dans l’eau
    }

    void FixedUpdate()
    {
        // Entrée utilisateur
        float moveInput = Input.GetAxis("Vertical");   // W/S ou flèches ↑/↓
        float turnInput = Input.GetAxis("Horizontal"); // A/D ou flèches ←/→

        // Appliquer la force en avant
        rb.AddForce(transform.forward * moveInput * speed);

        // Tourner le bateau
        if (moveInput != 0)
        {
            Quaternion turnOffset = Quaternion.Euler(0, turnInput * turnSpeed * Time.fixedDeltaTime, 0);
            rb.MoveRotation(rb.rotation * turnOffset);
        }
    }
}
