using System;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshProUGUI))]
public class RoundTimer : MonoBehaviour
{
    [Min(1f)] public float timeLimit = 60f;

    private TextMeshProUGUI timerText;
    private float timeRemaining;
    private bool isRunning;
    private Action onTimerFinished;

    void Awake()
    {
        timerText = GetComponent<TextMeshProUGUI>();
    }

    void Update()
    {
        if (isRunning)
        {
            timeRemaining = Mathf.Max(0f, timeRemaining - Time.deltaTime);
            UpdateTimerText();

            if (timeRemaining <= 0f)
            {
                StopTimer();
                onTimerFinished?.Invoke();
            }
        }
    }

    public void StartTimer(Action onFinished)
    {
        timeRemaining = timeLimit;
        onTimerFinished = onFinished;
        isRunning = true;
        gameObject.SetActive(true);
        UpdateTimerText();
    }

    public void StopTimer()
    {
        isRunning = false;
    }

    void UpdateTimerText()
    {
        float seconds = Mathf.Round(timeRemaining);
        timerText.text = $"Time: {seconds} s";
    }
}
