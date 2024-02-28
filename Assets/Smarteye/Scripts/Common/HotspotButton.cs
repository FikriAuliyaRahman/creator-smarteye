using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HotspotButton : MonoBehaviour
{
    [SerializeField]
    private GameEvent OnButtonHotspotEnter;
    [SerializeField]
    private GameEvent OnButtonHotspotExit;
    [SerializeField]
    private GameEvent OnButtonHotspotDrag;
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
    private Image image;
    [SerializeField]
    private Sprite img1;
    [SerializeField]
    private Sprite img2;
    [SerializeField]
    private Sprite img3;
    [SerializeField]
    private Sprite img4;
    [SerializeField]
    private Text titleToolTip;
    [SerializeField]
    private Text descToolTip;
    [SerializeField]
    private Animator buttonAnimator;
    [SerializeField]
    private Animator tooltipAnimator;
    [SerializeField]
    private GameObject buttonShiningImage;
    [SerializeField]
    private GameObject extraIcon;
    [SerializeField]
    private bool isPreview;

    private void OnEnable() {
        DeactiveAllPopup();
    }

    public void OnPreview() {
        isPreview = true;
        canvasButton.SetActive(true);
        DeactiveAllPopup();
    }

    public void OnMain() {
        isPreview = false;
        canvasButton.SetActive(true);
        DeactiveAllPopup();
    }

    public void DeactiveAllPopup() {
        configureRoomInfo.canvasInfo.SetActive(false);
        configureImage.canvasImage.SetActive(false);
        configureVideo.canvasVideo.SetActive(false);
    }

    public void InitObj(HotspotObj _hotspotObj) {
        hotspotObj = _hotspotObj;
        UpdateSprite(hotspotObj.GetDataTitle());
        UpdateRotation();
    }

    public void OnRefreshContent() {
        titleToolTip.text = $"{hotspotObj.GetDataTitle()}";
    }

    public void UpdateSprite(string title) {
        switch (hotspotObj.GetHotspotType()) {
            case HotspotType.Navigation:
            image.sprite = img1;
            descToolTip.text = $"Click to move here";
            buttonShiningImage.SetActive(false);
            extraIcon.SetActive(true);
            buttonAnimator.SetLayerWeight(1, 1);
            break;
            case HotspotType.TextPopup:
            image.sprite = img2;
            descToolTip.text = $"Click to open";
            buttonShiningImage.SetActive(true);
            extraIcon.SetActive(false);
            buttonAnimator.SetLayerWeight(1, 0);
            break;
            case HotspotType.ImagePopup:
            image.sprite = img3;
            descToolTip.text = $"Click to open";
            buttonShiningImage.SetActive(true);
            extraIcon.SetActive(false);
            buttonAnimator.SetLayerWeight(1, 0);
            break;
            case HotspotType.VideoPopup:
            image.sprite = img4;
            descToolTip.text = $"Click to open";
            buttonShiningImage.SetActive(true);
            extraIcon.SetActive(false);
            buttonAnimator.SetLayerWeight(1, 0);
            break;
            default:
            break;
        }
        titleToolTip.text = $"{title}";
    }

    public void UpdateRotation() {
        this.transform.localRotation = Quaternion.Euler(hotspotObj.hotspotRotation);
    }

    public void OnSelectHotspotButton() {
        if (isPreview) {
            tooltipAnimator.SetTrigger("EaseOut");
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
        switch (hotspotObj.GetHotspotType()) {
            case HotspotType.Navigation:
            buttonAnimator.SetLayerWeight(1, 1);
            break;
            case HotspotType.TextPopup:
            buttonAnimator.SetLayerWeight(1, 0);
            break;
            case HotspotType.ImagePopup:
            buttonAnimator.SetLayerWeight(1, 0);
            break;
            case HotspotType.VideoPopup:
            buttonAnimator.SetLayerWeight(1, 0);
            break;
            default:
            break;
        }
    }

    public void OnButtonStartDrag() {
        if (isPreview)
            return;
        StaticData.currentButtonHotspotTransform = this.transform;
        OnButtonHotspotEnter.Raise();
    }

    public void OnButtonEndDrag() {
        if (isPreview)
            return;
        StaticData.currentButtonHotspotTransform = null;
        OnButtonHotspotExit.Raise();
    }

    public void OnButtonDrag() {
        if(StaticData.currentButtonHotspotTransform == this.transform && outline.activeSelf) {
            OnButtonHotspotDrag.Raise();
            float xRotation = this.transform.localEulerAngles.x;
            float yRotation = this.transform.localEulerAngles.y;
            xRotation = xRotation > 180 ? xRotation - 360 : xRotation;
            yRotation = yRotation > 180 ? yRotation - 360 : yRotation;
            Vector3 UpdatedRotation = new Vector3(xRotation, yRotation, 0);
            hotspotObj.SetFieldRotation(UpdatedRotation);
        }
    }
}
