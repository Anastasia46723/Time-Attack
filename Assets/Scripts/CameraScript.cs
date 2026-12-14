using UnityEngine;

public class CameraScript : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0f, 1f, -10f);
    [SerializeField] private float speed = 6f;

    void LateUpdate()
    {
        Vector3 destino = target.position + offset;
        transform.position = Vector3.Lerp(transform.position, destino, speed * Time.deltaTime);
    }
}
