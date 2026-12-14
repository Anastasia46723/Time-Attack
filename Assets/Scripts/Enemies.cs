using UnityEngine;

public class Enemies : MonoBehaviour
{
    [SerializeField] private int direction = -1;
    [SerializeField] private float speed = 1f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
   
        transform.position += Vector3.right * direction * speed * Time.deltaTime;
    }
}
