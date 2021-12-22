using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MainHandler : PanelObject {
    [SerializeField]
    private GameEvent OnWelcomePanel;
    [SerializeField]
    private GameEvent OnEditPanel;
    [SerializeField]
    private GameObject content_Start;
    [SerializeField]
    private List<GameObject> content_Edit;
    [SerializeField]
    private Text text_EditModeHeader;
    [SerializeField]
    private ComponentTab sceneComponentTab;
    [SerializeField]
    private ComponentTab hotspotComponentTab;
    private ComponentTab currentComponentTab;
    [SerializeField]
    private GameEvent OnActiveMain;
    [SerializeField]
    private GameEvent OnActiveEdit;

    public static MainHandler Instance { get; private set; }

    private void Awake() {
        if (Instance == null) {
            Instance = this;
        } else {
            Destroy(this);
        }
    }

    public void DeselectAllTab() {
        sceneComponentTab.OnDeselect();
        hotspotComponentTab.OnDeselect();
    }

    public void InitHandler() {
        SetOverlayToPanelHandler();
        OnActiveMain.Raise();
        OpenContentStart();
    }

    public void SetHandler() {
        SetOverlayToPanelHandler();
        OnActiveEdit.Raise();
        BackHandler.Instance.AssignBackEvent(null);
    }

    public void OpenSceneComponent() {
        if (string.IsNullOrEmpty(SessionHandler.Instance.ProjectDataName)) return;
        SetCurrentComponentTab(sceneComponentTab);
    }

    public void OpenHotspotComponent() {
        if (string.IsNullOrEmpty(SessionHandler.Instance.ProjectDataName)) return;
        SetCurrentComponentTab(hotspotComponentTab);
    }

    private void SetCurrentComponentTab(ComponentTab tab) {
        if(currentComponentTab != null) {
            currentComponentTab.OnDeselect();
        }
        currentComponentTab = tab;
        currentComponentTab.OnSelect();
    }

    public void OpenContentStart() {
        content_Start.SetActive(true);
        for (int i = 0; i < content_Edit.Count; i++) {
            content_Edit[i].SetActive(false);
        }
        SetEditModeHeader("Welcome");
        ProjectHandler.Instance.InitHandler();
        OnWelcomePanel.Raise();
    }

    public void OpenContentEdit() {
        content_Start.SetActive(false);
        for (int i = 0; i < content_Edit.Count; i++) {
            content_Edit[i].SetActive(true);
        }
        SetHeaderTitleWithProjectName();
        OpenSceneComponent();
        ProjectHandler.Instance.InitHandler();
        OnEditPanel.Raise();
    }

    public void SetHeaderTitleWithProjectName() {
        SetEditModeHeader(SessionHandler.Instance.ProjectDataName);
    }

    private void SetEditModeHeader(string title) {
        text_EditModeHeader.text = title;
    }
}
