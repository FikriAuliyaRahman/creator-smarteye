using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MainHandler : PanelObject {
    [SerializeField]
    private GameObject content_Start;
    [SerializeField]
    private GameObject content_Edit;
    [SerializeField]
    private Text text_EditModeHeader;

    public static MainHandler Instance { get; private set; }

    private void Awake() {
        if (Instance == null) {
            Instance = this;
        } else {
            Destroy(this);
        }
    }

    public void InitHandler() {
        SetOverlayToPanelHandler();
        OpenContentStart();
    }

    public void OpenContentStart() {
        content_Start.SetActive(true);
        content_Edit.SetActive(false);
        SetEditModeHeader("Welcome");
        ProjectHandler.Instance.InitHandler();
    }

    public void OpenContentEdit() {
        content_Start.SetActive(false);
        content_Edit.SetActive(true);
        SetEditModeHeader(SessionHandler.Instance.ProjectDataName);
        ProjectHandler.Instance.InitHandler();
    }

    private void SetEditModeHeader(string title) {
        text_EditModeHeader.text = title;
    }
}
