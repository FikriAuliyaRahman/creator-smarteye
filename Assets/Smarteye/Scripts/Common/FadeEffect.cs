using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class FadeEffect : MonoBehaviour
{
    public bool fading;
    public UnityEvent doneEvent;

    public RawImage rawImage;
    public static FadeEffect Instance;

    private void Awake() {
        if (Instance == null) {
            Instance = this;
        } else {
            Destroy(this);
        }
        rawImage.color = new Color(0, 0, 0, 1);
    }

    public IEnumerator FadeInAndOut() {
        fading = true;
        yield return StartCoroutine(PlayFx(0, 1, 0.5f));
        doneEvent.Invoke();
        yield return StartCoroutine(PlayFx(1, 0, 0.5f));
        fading = false;
    }

    public IEnumerator FadeOut() {
        fading = true;
        doneEvent.Invoke();
        yield return StartCoroutine(PlayFx(1, 0, 1f));
        fading = false;
    }

    public IEnumerator FadeIn() {
        fading = true;
        yield return StartCoroutine(PlayFx(0, 1, 1f));
        doneEvent.Invoke();
        fading = false;
    }

    private IEnumerator PlayFx(float startAlpha, float endAlpha, float time) {
        float elapsedTime = 0;
        Color startColor = new Color(0, 0, 0, startAlpha);
        Color endColor = new Color(0, 0, 0, endAlpha);
        while (elapsedTime <= time) {
            rawImage.color = Color.Lerp(startColor, endColor, elapsedTime / time);
            elapsedTime += Time.deltaTime;
            yield return new WaitForEndOfFrame();
        }
        rawImage.color = endColor;
    }
}
