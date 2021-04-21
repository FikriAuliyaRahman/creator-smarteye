using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PreviewHandler : PanelObject {
    public event Action OnActivePreview;
    public static PreviewHandler Instance { get; private set; }

    private void Awake() {
        if (Instance == null) {
            Instance = this;
        } else {
            Destroy(this);
        }
    }

    public void InitHandler() {
        SetOverlayToPanelHandler();
        OnActivePreview.Invoke();
    }
}
