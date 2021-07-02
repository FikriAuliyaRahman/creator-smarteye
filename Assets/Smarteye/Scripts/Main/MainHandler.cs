using System;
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
    [SerializeField]
    private ComponentTab sceneComponentTab;
    [SerializeField]
    private ComponentTab hotspotComponentTab;
    private ComponentTab currentComponentTab;
    public event Action OnActiveMain;

    public static MainHandler Instance { get; private set; }

    private void Awake() {
        if (Instance == null) {
            Instance = this;
        } else {
            Destroy(this);
        }
        sceneComponentTab.OnDeselect();
        hotspotComponentTab.OnDeselect();
    }

    public void InitHandler() {
        SetOverlayToPanelHandler();
        OnActiveMain();
        OpenContentStart();
    }

    public void SetHandler() {
        SetOverlayToPanelHandler();
        OnActiveMain();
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
        content_Edit.SetActive(false);
        SetEditModeHeader("Welcome");
        ProjectHandler.Instance.InitHandler();
    }

    public void OpenContentEdit() {
        content_Start.SetActive(false);
        content_Edit.SetActive(true);
        SetHeaderTitleWithProjectName();
        OpenSceneComponent();
        ProjectHandler.Instance.InitHandler();
    }

    public void SetHeaderTitleWithProjectName() {
        SetEditModeHeader(SessionHandler.Instance.ProjectDataName);
    }

    private void SetEditModeHeader(string title) {
        text_EditModeHeader.text = title;
    }
}
