using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerScript : MonoBehaviour
{
    PlayerInput input;
    Rigidbody2D playerBody;

    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundRadius = 0.15f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float speed = 6f;
    bool isGrounded;
    public bool hasKey;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        input = GetComponent<PlayerInput>();
        playerBody = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 Move = input.actions["Move"].ReadValue<Vector2>();
        float Jump = input.actions["Jump"].ReadValue<float>();
        Vector2 JumpVector = new Vector2 (0f, Jump);
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundRadius, groundLayer);
        playerBody.linearVelocity = new Vector2(Move.x * speed, playerBody.linearVelocity.y);
        if (isGrounded)
        {
           playerBody.AddForce(JumpVector * 23f); 
        }
    }
   
}
