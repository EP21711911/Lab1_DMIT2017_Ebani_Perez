using UnityEngine;
using TMPro;
using System.Collections;

public class RaceTimer : MonoBehaviour
{
    public static RaceTimer Instance;

    public TextMeshProUGUI timerText;

    float time;
    Coroutine Timer;

    void Awake()
    {
        if (Instance != null) Destroy(gameObject);
        else Instance = this;
    }

    public void StartTimer() { 
        time = 0f;

        if (Timer != null)
        {
            StopCoroutine(Timer);
        }

        Timer = StartCoroutine(TimerCoroutine());
}

    public float StopTimer()
    {
        if (Timer != null)
        {
            StopCoroutine(Timer);
        }

        Timer = null;
        return time;
    }
    IEnumerator TimerCoroutine()
    {
        while (true)
        {
            time += Time.deltaTime;
            timerText.text = ($"Timer: {time.ToString("F2")}");
            yield return null;
        }
    }
}
