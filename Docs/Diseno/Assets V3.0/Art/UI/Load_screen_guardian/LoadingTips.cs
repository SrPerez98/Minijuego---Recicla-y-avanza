using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

// Shows random recycling tips one after another while the next scene loads.
public class LoadingTips : MonoBehaviour
{
    [SerializeField] TMP_Text tipText;          // usa la fuente Pixelify Sans
    [SerializeField] TMP_Text loadingText;      // "CARGANDO"
    [SerializeField] float tipSeconds = 3.5f;
    [SerializeField] string sceneToLoad = "Level1";
    [TextArea] [SerializeField] List<string> tips;   // pega aquí consejos.txt

    IEnumerator Start()
    {
        var op = SceneManager.LoadSceneAsync(sceneToLoad);
        op.allowSceneActivation = false;
        StartCoroutine(Dots());
        int last = -1;
        float t = tipSeconds;
        while (op.progress < 0.9f || t > 0f)
        {
            if (t >= tipSeconds || t <= 0f)
            {
                int i; do { i = Random.Range(0, tips.Count); } while (i == last && tips.Count > 1);
                last = i; tipText.text = tips[i]; t = tipSeconds;
            }
            t -= Time.unscaledDeltaTime;
            if (op.progress >= 0.9f && t < tipSeconds - 1.5f) break; // mínimo 1.5 s visible
            yield return null;
        }
        op.allowSceneActivation = true;
    }

    IEnumerator Dots()
    {
        int n = 0;
        while (true) { loadingText.text = "CARGANDO" + new string('.', n % 4); n++; yield return new WaitForSecondsRealtime(0.35f); }
    }
}
