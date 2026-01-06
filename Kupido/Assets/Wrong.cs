using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Wrong : MonoBehaviour
{
    Image image;

    void Start()
    {
        image = GetComponent<Image>();
    }

    public void wrong() // Call this method to start the fade
    {
        StartCoroutine(FadeToOpacity(0.5f, 0.3f)); // Example: fade to 50% opacity over 1 second
    }

    private IEnumerator FadeToOpacity(float targetAlpha, float duration)
    {
        Color color = image.color;
        float startAlpha = color.a;

        // Fade to target alpha
        for (float t = 0; t < duration; t += Time.deltaTime)
        {
            color.a = Mathf.Lerp(startAlpha, targetAlpha, t / duration);
            image.color = color;
            yield return null;
        }

        color.a = targetAlpha; // Ensure alpha is exactly at the target
        image.color = color;

        // Wait briefly at the target opacity
        yield return new WaitForSeconds(0.0f);

        // Fade back to transparent
        float fadeBackDuration = 0.3f; // Adjust the fade-back duration as needed
        for (float t = 0; t < fadeBackDuration; t += Time.deltaTime)
        {
            color.a = Mathf.Lerp(targetAlpha, 0f, t / fadeBackDuration);
            image.color = color;
            yield return null;
        }

        color.a = 0f; // Ensure it's fully transparent at the end
        image.color = color;
    }
}
