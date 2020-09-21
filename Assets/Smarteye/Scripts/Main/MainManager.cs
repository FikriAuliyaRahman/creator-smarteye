using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainManager : MonoBehaviour
{
    public static MainManager Instance { get; private set; }

    private void Awake() {
        if (Instance == null) {
            Instance = this;
        } else {
            Destroy(this);
        }
    }

    private IEnumerator Start() {
        yield return new WaitForEndOfFrame();
        StartCoroutine(ServerUrlHandler.Instance.SetServerUrl());
        SessionHandler.Instance.ClearProjectData();
        SceneComponentHandler.Instance.ClearSceneComponent();
        AudioLibraryHandler.Instance.InitHandler();
        OpenMain();
    }

    public void OpenMain() {
        MainHandler.Instance.InitHandler();
        BackHandler.Instance.AssignBackEvent(null);
    }

    public void Logout() {
        SessionHandler.Instance.Logout();
        LoadStartScene();
    }

    public void LoadStartScene() {
        SceneLoader.Instance.LoadScene("Start");
    }
}
