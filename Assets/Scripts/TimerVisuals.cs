using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TimerVisual : MonoBehaviour
{
    [SerializeField] Image timerImage;
    [SerializeField] Timer timerScript;

    [Header("Animation Settings")]
    [SerializeField] float warningThreshold = 0.4f;
    [SerializeField] float animationDuration = 1.0f;
    [SerializeField] Vector3 normalScale = Vector3.one;
    [SerializeField] Vector3 enlargedScale = new Vector3(1.2f, 1.2f, 1.2f);

    private bool isEnlarging = false;
    private float animationTimer = 0f;

    void Update()
    {
        // Check if the song is running at high speed
        if (timerScript.audioSource.pitch > 1.0f)
        {
            // Play animation only if the song is running at high speed
            if (timerScript.fillFraction <= warningThreshold)
            {
                if (!isEnlarging)
                {
                    isEnlarging = true;
                    animationTimer = 0f;
                }

                float t = animationTimer / animationDuration;
                if (isEnlarging)
                {
                    // Increase the size
                    timerImage.rectTransform.localScale = Vector3.Lerp(normalScale, enlargedScale, t);
                }
                else
                {
                    // Decrease the size
                    timerImage.rectTransform.localScale = Vector3.Lerp(enlargedScale, normalScale, t);
                }

                animationTimer += Time.deltaTime;
                if (animationTimer >= animationDuration)
                {
                    // Toggle the direction of animation
                    isEnlarging = !isEnlarging;
                    animationTimer = 0f;
                }
            }
            else
            {
                // Reset to normal size
                timerImage.rectTransform.localScale = normalScale;
            }
        }
        else
        {
            // Reset to normal size if the song is not running at high speed
            timerImage.rectTransform.localScale = normalScale;
        }
    }
}
