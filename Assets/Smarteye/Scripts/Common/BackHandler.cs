using System;
using UnityEngine;

public class BackHandler : MonoBehaviour {
    public event Action backEvent;
    private GameObject currentPage;

    public static BackHandler Instance { get; private set; }

    private void Awake() {
        if (Instance == null) {
            Instance = this;
        } else {
            Destroy(this);
        }
    }

    private void Update() {
        if (Input.GetKeyDown(KeyCode.Escape)) {
            Back();
        }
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
        ConfirmationHandler.Instance.ActivePanel("Close this application?", Application.Quit, null, false);
    }

    public void AssignBackEvent(Action eventToAssign) {
        backEvent = eventToAssign;
    }
}