using UnityEngine;
using UnityEngine.UI;

public class MoveBall : MonoBehaviour
{
    public float speed = 2f;
    public float jumpForce = 200f;

    public Text textScore;
    public Text winTextScore;
    public Text gameoverText;
    public SoundHandler soundHandler;

    public int score = 0;
    private bool isGrounded = false;

    Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            Debug.LogError("Rigidbody manquant sur l'objet !");
        }
    }

    void Update()
    {
        Jump(); 
    }

    void FixedUpdate()
    {
        Movement();
    }

    private void Movement()
    {
        float Hmove = Input.GetAxisRaw("Horizontal"); // (flèche gauche/droite ou A/D)
        float Vmove = Input.GetAxisRaw("Vertical");   //(flèche haut/bas ou W/S)

        // Récupère la direction de la caméra
        Vector3 cameraForward = Camera.main.transform.forward;//(men 9oddem
        Vector3 cameraRight = Camera.main.transform.right;//

        // Annule la composante verticale pour que le mouvement ne se fasse que sur X et Z
        cameraForward.y = 0;
        cameraRight.y = 0;

        // Normalise les vecteurs pour éviter que le mouvement soit trop rapide en diagonale
        cameraForward.Normalize();
        cameraRight.Normalize();

        // Crée un vecteur de mouvement relatif à la caméra en fonction des touches appuyées
        Vector3 moveBall = cameraForward * Vmove + cameraRight * Hmove;

        // Applique la force pour déplacer la balle
        rb.AddForce(moveBall * speed);
    }

    private void Jump()
    {
        // Si la touche "Espace" est enfoncée et que la balle est au sol, elle saute
        if (Input.GetKey(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            soundHandler.Sound("bounce"); // Joue un son de rebond
            isGrounded = false;
        }
    }

    private void OnCollisionStay(Collision collision)
    {
        // Assure que la balle est au sol lorsqu'elle touche un objet
        isGrounded = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        // Si la balle entre en collision avec un objet "Coin", le score augmente
        if (other.CompareTag("Coin"))
        {
            score=score+10;
            textScore.text = score.ToString();
            winTextScore.text = score.ToString();
            gameoverText.text = score.ToString();
            soundHandler.Sound("coin"); 
            Destroy(other.gameObject);  
        }
    }
}
