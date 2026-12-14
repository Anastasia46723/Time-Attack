using UnityEngine;

public class KeyScript : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerScript trig = other.GetComponent<PlayerScript>();
        if (trig != null)
        {
            trig.hasKey = true;
            Destroy(gameObject);
        }
    }
}