using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class PanelObject : MonoBehaviour
{
    public GameObject overlay;

    private void Start() {
        overlay.SetActive(false);
    }

    public void SetOverlayToPanelHandler() {
        PanelHandler.Instance.SetNewCurrentOverlay(overlay);
    }
}
