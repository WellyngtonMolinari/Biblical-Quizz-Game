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
    bool gameEnded = false;

    void Update()
    {
        UpdateTimer();

        if (!gameEnded && !songSpeededUp && timerValue < timeToCompleteQuestion * 0.4f && isAnsweringQuestion)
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
                ResetSongSpeed();

                // Play the wrong answer audio when the timer runs out
                SFXManager.instance.PlaySFX(1); // Play wrong sound effect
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
                songSpeededUp = false;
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
            audioSource.pitch = 1f;
        }
    }

    public void EndGame()
    {
        gameEnded = true;
        ResetSongSpeed();
    }
}
