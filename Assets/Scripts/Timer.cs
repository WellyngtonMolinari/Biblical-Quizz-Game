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
                ResetSongSpeed(); // Reset song speed when showing correct answer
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
                songSpeededUp = false; // Reset song speed flag for next question
            }
        }
    }

    void SpeedUpSong()
    {
        if (audioSource != null)
        {
            audioSource.pitch = 1.5f;
        }
    }

    void ResetSongSpeed()
    {
        if (audioSource != null)
        {
            audioSource.pitch = 1f; // Reset pitch to normal
        }
    }
}
