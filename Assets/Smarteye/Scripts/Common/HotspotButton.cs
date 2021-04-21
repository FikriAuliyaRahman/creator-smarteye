using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HotspotButton : MonoBehaviour
{
    [SerializeField]
    private GameObject outline;
    [SerializeField]
    private GameObject canvasButton;
    [SerializeField]
    private ConfigureRoomInfo configureRoomInfo;
    [SerializeField]
    private HotspotObj hotspotObj;
    [SerializeField]
    private bool isPreview;

    private void OnEnable() {
        PreviewHandler.Instance.OnActivePreview += OnPreview;
        MainHandler.Instance.OnActiveMain += OnMain;
        ClosePopUp();
    }

    private void OnDisable() {
        PreviewHandler.Instance.OnActivePreview -= OnPreview;
        MainHandler.Instance.OnActiveMain -= OnMain;
    }

    private void OnPreview() {
        isPreview = true;
        ClosePopUp();
    }

    private void OnMain() {
        isPreview = false;
        ClosePopUp();
    }

    public void InitObj(HotspotObj _hotspotObj) {
        hotspotObj = _hotspotObj;
        UpdateRotation();
    }

    public void UpdateRotation() {
        this.transform.localRotation = Quaternion.Euler(hotspotObj.hotspotRotation);
    }

    public void OnSelectHotspotButton() {
        if (isPreview) {
            hotspotObj.InteractHotspot(this);
        } else {
            hotspotObj.SelectHotspot();
        }
    }

    public void OpenRoomInfo(VrData.RoomInfo roomInfo) {
        configureRoomInfo.UpdatePreview(roomInfo);
        configureRoomInfo.canvasInfo.SetActive(true);
        canvasButton.SetActive(false);
    }

    public void SelectHotspot() {
        outline.SetActive(true);
    }

    public void DeselectHotspot() {
        outline.SetActive(false);
    }

    public void ClosePopUp() {
        configureRoomInfo.canvasInfo.SetActive(false);
        canvasButton.SetActive(true);
    }
}
