using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MainManager : MonoBehaviour
{
    public Text text;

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
        text.text = "Username : " + SessionHandler.Instance.CurrentUserData.name;
    }


    public void LoadStartScene() {
        SceneLoader.Instance.LoadScene("Start");
    }
}
