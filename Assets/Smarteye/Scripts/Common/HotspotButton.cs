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
    private ConfigRoomInfo configureRoomInfo;
    [SerializeField]
    private ConfigImage configureImage;
    [SerializeField]
    private ConfigVideo configureVideo;
    [SerializeField]
    private HotspotObj hotspotObj;
    [SerializeField]
    private bool isPreview;

    private void OnEnable() {
        PreviewHandler.Instance.OnActivePreview += OnPreview;
        MainHandler.Instance.OnActiveMain += OnMain;
        DeactiveAllPopup();
    }

    private void OnDisable() {
        PreviewHandler.Instance.OnActivePreview -= OnPreview;
        MainHandler.Instance.OnActiveMain -= OnMain;
    }

    private void OnPreview() {
        isPreview = true;
        DeactiveAllPopup();
    }

    private void OnMain() {
        isPreview = false;
        DeactiveAllPopup();
    }

    public void DeactiveAllPopup() {
        configureRoomInfo.canvasInfo.SetActive(false);
        configureImage.canvasImage.SetActive(false);
        configureVideo.canvasVideo.SetActive(false);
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

    public void OpenImage(VrData.ImageSlidePopup imagePopup) {
        configureImage.UpdatePreview(imagePopup);
        configureImage.canvasImage.SetActive(true);
        canvasButton.SetActive(false);
    }

    public void OpenVideo(VrData.VideoSlidePopup videoPopup) {
        configureVideo.UpdatePreview(videoPopup);
        configureVideo.canvasVideo.SetActive(true);
        canvasButton.SetActive(false);
    }

    public void SelectHotspot() {
        outline.SetActive(true);
    }

    public void DeselectHotspot() {
        outline.SetActive(false);
    }

    public void ClosePopUp(GameObject popup) {
        popup.SetActive(false);
        canvasButton.SetActive(true);
    }
}
