using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HotspotButton : MonoBehaviour
{
    public GameObject outline;
    public HotspotObj hotspotObj;

    public void InitObj(HotspotObj _hotspotObj) {
        hotspotObj = _hotspotObj;
        UpdateRotation();
    }

    public void UpdateRotation() {
        this.transform.localRotation = Quaternion.Euler(hotspotObj.hotspotRotation);
    }

    public void OnSelectHotspotButton() {
        hotspotObj.SelectHotspot();
    }

    public void SelectHotspot() {
        outline.SetActive(true);
    }

    public void DeselectHotspot() {
        outline.SetActive(false);
    }
}
