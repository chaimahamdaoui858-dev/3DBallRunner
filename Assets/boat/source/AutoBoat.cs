using UnityEngine;

public class AutoBoat : MonoBehaviour
{
    public float speed = 5f;

    void Update()
    {
        // Mouvement automatique vers l'avant
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }
}
