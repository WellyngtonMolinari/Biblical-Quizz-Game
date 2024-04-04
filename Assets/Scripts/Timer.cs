using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Timer : MonoBehaviour
{
    [SerializeField] float timeToCompleteQuestion = 30f;
    [SerializeField] float timeToShowCorrectAnswer = 10f;

    public bool loadNextQuestion;
    public bool isAnsweringQuestion;
    public float fillFraction;

    float timerValue;

    // Reference to your AudioSource component
    public AudioSource audioSource;
    bool songSpeededUp = false;

    void Update()
    {
        UpdateTimer();

        // Check if it's time to speed up the song
        if (!songSpeededUp && timerValue < timeToCompleteQuestion * 0.4f)
        {
            SpeedUpSong();
            songSpeededUp = true;
        }
    }

    public void CancelTimer()
    {
        timerValue = 0;
    }

    void UpdateTimer()
    {
        timerValue -= Time.deltaTime;

        if (isAnsweringQuestion)
        {
            if (timerValue > 0)
            {
                fillFraction = timerValue / timeToCompleteQuestion;
            }
            else
            {
                isAnsweringQuestion = false;
                timerValue = timeToShowCorrectAnswer;
            }
        }
        else
        {
            if (timerValue > 0)
            {
                fillFraction = timerValue / timeToShowCorrectAnswer;
            }
            else
            {
                isAnsweringQuestion = true;
                timerValue = timeToCompleteQuestion;
                loadNextQuestion = true;
            }
        }
    }

    // Function to speed up the song
    void SpeedUpSong()
    {
        if (audioSource != null)
        {
            // Increase the pitch to speed up the song
            audioSource.pitch = 1.5f; // You can adjust this value as needed
        }
    }
}
