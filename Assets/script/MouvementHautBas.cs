using UnityEngine;

public class MouvementHautBas : MonoBehaviour
{
    public float amplitude = 2f;    // Qadeh yitla3 w yihbet
    public float vitesse = 2f;    

    private float positionInitialeY;

    void Start()
    {
        positionInitialeY = transform.position.y; 
    }

    void Update()
    {
        // Création du mouvement haut/bas
        float offset = Mathf.Sin(Time.time * vitesse) * (amplitude / 2f);
        float nouvelleY = positionInitialeY + offset;

        transform.position = new Vector3(transform.position.x, nouvelleY, transform.position.z);
    }
}
