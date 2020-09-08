using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LoadingManager : MonoBehaviour {
    public Image loadingBar;
    private string sceneNameToLoad;

    private IEnumerator Start() {
        yield return new WaitForEndOfFrame();
        sceneNameToLoad = StaticData.sceneToLoad;
        StartCoroutine(LoadYourAsyncScene());
    }

    IEnumerator LoadYourAsyncScene() {
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneNameToLoad);
        while (!asyncLoad.isDone) {
            loadingBar.fillAmount = asyncLoad.progress;
            yield return null;
        }
    }
}
