using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerScript : MonoBehaviour
{
    PlayerInput input;
    Rigidbody2D playerBody;
    SpriteRenderer sprite;

    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundRadius = 0.15f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float speed = 6f;
    [SerializeField] private float jumpForce = 7f;
    [SerializeField] private float deathY = -3f;

    bool isGrounded;
    float moveX;
    public bool hasKey;

    void Start()
    {
        input = GetComponent<PlayerInput>();
        playerBody = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        // entrada
        moveX = input.actions["Move"].ReadValue<Vector2>().x;

        // ¿toca el suelo?
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundRadius, groundLayer);

        // salto: solo en el frame en que se pulsa y solo desde el suelo
        if (input.actions["Jump"].WasPressedThisFrame() && isGrounded)
        {
            playerBody.linearVelocity = new Vector2(playerBody.linearVelocity.x, jumpForce);
        }

        // mirar hacia donde se mueve
        if (moveX != 0) sprite.flipX = moveX < 0;

        // si cae al vacío, muere
        if (transform.position.y < deathY) Die();
    }

    void FixedUpdate()
    {
        playerBody.linearVelocity = new Vector2(moveX * speed, playerBody.linearVelocity.y);
    }

    public void Die()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
