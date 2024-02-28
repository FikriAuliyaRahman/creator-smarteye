using System;
using UnityEngine;

public class BackHandler : MonoBehaviour {
    public event Action backEvent;
    private GameObject currentPage;
    public event Action backEventCache;

    public static BackHandler Instance { get; private set; }

    private void Awake() {
        if (Instance == null) {
            Instance = this;
        } else {
            Destroy(this);
        }
        Application.wantsToQuit += UserQuit;
    }

    private void OnDestroy() {
        Application.wantsToQuit -= UserQuit;
    }

    private bool UserQuit() {
        if(SessionHandler.Instance.ProjectData.projectTitle.Length > 0) {
            ConfirmationHandler.Instance.ActivePanel("Are you sure want to quit?\nUnsaved project will be lost.", QuitApp, null, false);
            return false;
        } else {
            return true;
        }
    }

    private void Update() {
        if (Input.GetKeyDown(KeyCode.Escape)) {
            Back();
        }
    }

    public void UpdateBackEventCache() {
        backEventCache = backEvent;
    }

    public void SetBackEventWithCache() {
        backEvent = backEventCache;
    }

    public void Back() {
        if (ProcessNotifHandler.Instance.IsOverlayActive()) {
            return;
        }
        if (MessageHandler.Instance.IsOverlayActive()) {
            MessageHandler.Instance.Ok();
        } else if (ConfirmationHandler.Instance.IsOverlayActive()) {
            ConfirmationHandler.Instance.Yes();
        } else if (backEvent != null) {
            backEvent.Invoke();
        } else {
            ConfirmQuitApp();
        }
    }

    public void ConfirmQuitApp() {
        if (SessionHandler.Instance.ProjectData.projectTitle.Length > 0) {
            ConfirmationHandler.Instance.ActivePanel("Are you sure want to quit?\nUnsaved project will be lost.", QuitApp, null, false);
        } else {
            ConfirmationHandler.Instance.ActivePanel("Are you sure want to quit?", QuitApp, null, false);
        } 
    }

    private void QuitApp() {
        Application.wantsToQuit -= UserQuit;
        Application.Quit();
    }

    public void AssignBackEvent(Action eventToAssign) {
        backEvent = eventToAssign;
    }
}