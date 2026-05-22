using UnityEngine;
using System.Collections;

public class MenuUIManager : MonoBehaviour
{
    [SerializeField] private GameObject SplashArt;
    [SerializeField] private CanvasGroup SplashGroup;

    public void SceneTransUI(float transTimer)
    {
        StopAllCoroutines();
        StartCoroutine(SplashFade(transTimer));
    }

    private IEnumerator SplashFade(float transTimer)
    {   
        float fadeInTime = transTimer / 2f;
        float holdTime = transTimer / 2f;
       

        SplashArt.SetActive(true);
        SplashGroup.alpha = 0f;

        yield return Fadeto(1f, fadeInTime);
        yield return new WaitForSeconds(holdTime);
    }

    private IEnumerator Fadeto(float targetAlpha, float duration)
    {
        float startAlpha = SplashGroup.alpha;
        float time = 0f;

        while (time < duration)
        {
            time += Time.deltaTime;
            SplashGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, time/duration);
            yield return null;
        }

        SplashGroup.alpha = targetAlpha;
    }

}
