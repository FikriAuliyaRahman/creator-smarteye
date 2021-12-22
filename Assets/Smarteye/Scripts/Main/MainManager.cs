using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainManager : MonoBehaviour
{
    [SerializeField]
    private GameObject degreeGuide;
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
        SessionHandler.Instance.ReadSettingData();
        SessionHandler.Instance.ClearProjectData();
        SceneComponentHandler.Instance.ClearSceneComponent();
        OpenMain();
    }

    public void OpenMain() {
        MainHandler.Instance.InitHandler();
        BackHandler.Instance.AssignBackEvent(null);
    }

    public void ConfirmBackToMain() {
        ConfirmationHandler.Instance.ActivePanel("Are you sure want to back to welcome page?\nUnsaved project will be lost.", OpenMain);
    }

    public void Logout() {
        ConfirmationHandler.Instance.ActivePanel("Are you sure want to logout?\nUnsaved project will be lost.", ConfirmLogout);
    }

    public void ConfirmLogout() {
        SessionHandler.Instance.Logout();
        LoadStartScene();
    }

    public void SaveProject() {
        SessionHandler.Instance.SetImageSlideData();
        SessionHandler.Instance.WriteVrData();
        ToastMessageHandler.Instance.ActiveToastMessageWithTime("Project has been saved", 2f);
    }

    public void PreviewProject() {
        if (string.IsNullOrEmpty(SessionHandler.Instance.ProjectDataName)) return;
        PreviewHandler.Instance.InitHandler();
        BackHandler.Instance.AssignBackEvent(MainHandler.Instance.SetHandler);
    }

    public void LoadStartScene() {
        SceneLoader.Instance.LoadScene("Start");
    }

    public void SetDegreeGuide(bool isActive) {
        degreeGuide.SetActive(isActive);
    }
}
