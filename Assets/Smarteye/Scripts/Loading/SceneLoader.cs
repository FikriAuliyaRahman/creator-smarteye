using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour {

    public static SceneLoader Instance { get; private set; }

    private void Awake() {
        if (Instance == null) {
            Instance = this;
        } else {
            Destroy(this);
        }
    }

    public void LoadScene(string sceneName) {
        if (!Application.CanStreamedLevelBeLoaded(sceneName)) {
            Debug.LogWarning("Scene name is not available");
            return;
        }
        StaticData.sceneToLoad = sceneName;
        LoadLoadingScene();
    }

    private void LoadLoadingScene() {
        SceneManager.LoadScene("Loading");
    }
}
