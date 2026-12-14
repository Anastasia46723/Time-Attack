using UnityEngine;

public class CheckpointScript : MonoBehaviour
{
    [SerializeField] private float bonusTime = 8f;
    private bool used = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (used) return;                                   // cada checkpoint funciona una sola vez
        if (other.GetComponent<PlayerScript>() == null) return;

        used = true;
        TimerScript.instance.AddTime(bonusTime);
        GetComponent<SpriteRenderer>().color = Color.green; // se ve que ya está cogido
        Debug.Log("Checkpoint: +" + bonusTime + " s");
    }
}
