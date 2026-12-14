using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class TimerScript : MonoBehaviour
{
    public static TimerScript instance;   // acceso desde los checkpoints y la puerta

    [SerializeField] private float timeLeft = 15f;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private GameObject winText;
    [SerializeField] private GameObject loseText;

    private bool stopped = false;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        Time.timeScale = 1f;   // por si la partida anterior terminó con la victoria (timeScale = 0)
    }

    void Update()
    {
        if (stopped) return;

        timeLeft -= Time.deltaTime;

        if (timeLeft <= 0f)
        {
            timeLeft = 0f;
            stopped = true;
            loseText.SetActive(true);
            Invoke(nameof(Restart), 2f);   // a los 2 segundos, otra vez
        }

        timerText.text = "Tiempo: " + Mathf.CeilToInt(timeLeft);
    }

    public void AddTime(float seconds)
    {
        if (stopped) return;
        timeLeft += seconds;
    }

    public void Win()
    {
        if (stopped) return;   // si el tiempo ya se acabó, no se puede ganar
        stopped = true;
        winText.SetActive(true);
        Time.timeScale = 0f;
    }

    void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
