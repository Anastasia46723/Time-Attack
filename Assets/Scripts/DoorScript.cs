using UnityEngine;

public class DoorScript : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerScript trig = other.GetComponent<PlayerScript>();
        if (trig == null) return;

        if (trig.hasKey)
        {
            Debug.Log("¡Has ganado!");
            Time.timeScale = 0f;
        }
    }
}