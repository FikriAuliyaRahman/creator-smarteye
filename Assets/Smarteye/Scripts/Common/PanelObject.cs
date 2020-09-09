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
        ToastMessageHandler.Instance.DeactiveToastMessage();
        PanelHandler.Instance.SetNewCurrentOverlay(overlay);
    }
}
