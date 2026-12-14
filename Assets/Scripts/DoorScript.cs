using UnityEngine;

public class DoorScript : MonoBehaviour
{
    [SerializeField] private GameObject needKeyText;   // texto «Necesitas la llave» en pantalla

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerScript player = other.GetComponent<PlayerScript>();
        if (player == null) return;

        if (player.hasKey)
        {
            TimerScript.instance.Win();   // checkpoint final
        }
        else
        {
            Debug.Log("Necesitas la llave");
            needKeyText.SetActive(true);
            CancelInvoke(nameof(HideText));
            Invoke(nameof(HideText), 2f);
        }
    }

    void HideText()
    {
        needKeyText.SetActive(false);
    }
}
