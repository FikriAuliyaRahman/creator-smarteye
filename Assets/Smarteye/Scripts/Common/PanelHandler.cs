using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PanelHandler : MonoBehaviour
{
    private GameObject currentOverlay;

    public static PanelHandler Instance { get; private set; }

    private void Awake() {
        if (Instance == null) {
            Instance = this;
        } else {
            Destroy(this);
        }
    }

    public void SetNewCurrentOverlay(GameObject overlay) {
        DeactiveCurrentOverlay();
        currentOverlay = overlay;
        ActiveCurrentOverlay();
    }

    public void ActiveCurrentOverlay() {
        if (currentOverlay == null) return;
        currentOverlay.SetActive(true);
    }

    public void DeactiveCurrentOverlay() {
        if (currentOverlay == null) return;
        currentOverlay.SetActive(false);
    }
}
