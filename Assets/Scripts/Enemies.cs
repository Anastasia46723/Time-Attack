using UnityEngine;

public class Enemies : MonoBehaviour
{
    [SerializeField] private float speed = 1.2f;
    [SerializeField] private float distance = 1.5f;   // cuánto se aleja a izquierda/derecha del punto inicial
    private int direction = -1;
    private Vector3 startPos;
    private SpriteRenderer sprite;

    void Start()
    {
        startPos = transform.position;
        sprite = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        transform.position += Vector3.right * direction * speed * Time.deltaTime;

        if (transform.position.x > startPos.x + distance) direction = -1;
        if (transform.position.x < startPos.x - distance) direction = 1;

        sprite.flipX = direction > 0;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerScript player = other.GetComponent<PlayerScript>();
        if (player != null) player.Die();
    }
}
