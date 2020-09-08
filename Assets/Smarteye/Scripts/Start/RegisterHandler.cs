using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RegisterHandler : PanelObject
{
    public static RegisterHandler Instance { get; private set; }

    private void Awake() {
        if (Instance == null) {
            Instance = this;
        } else {
            Destroy(this);
        }
    }

    public void InitHandler() {
        SetOverlayToPanelHandler();
    }
}
