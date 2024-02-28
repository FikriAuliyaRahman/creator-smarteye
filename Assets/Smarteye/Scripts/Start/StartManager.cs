using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartManager : MonoBehaviour
{
    public static StartManager Instance { get; private set; }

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
        SessionHandler.Instance.ReadSettingData();
        if (string.IsNullOrEmpty(SessionHandler.Instance.CurrentUserData.token)) {

            OpenLogin();
        } else {
            LoadMainScene();
        }
    }

    public void OpenLogin() {
        LoginHandler.Instance.InitHandler();
        BackHandler.Instance.AssignBackEvent(null);
    }

    public void OpenRegister() {
        RegisterHandler.Instance.InitHandler();
        BackHandler.Instance.AssignBackEvent(OpenLogin);
    }

    public void LoadMainScene() {
        SceneLoader.Instance.LoadScene("Main");
    }
}
