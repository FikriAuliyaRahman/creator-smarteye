using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainHandler : PanelObject
{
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
        ProjectHandler.Instance.CloseNewProject();
    }
}
