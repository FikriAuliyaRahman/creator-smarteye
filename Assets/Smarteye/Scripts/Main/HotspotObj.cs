using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;

public enum HotspotType {
    Navigation,
    TextPopup,
    ImagePopup,
    VideoPopup
}

public class HotspotObj : MonoBehaviour
{
    [SerializeField]
    private HotspotType type;
    [SerializeField]
    private Transform buttonInfo;
    [SerializeField]
    private GameEvent OnButtonInfoEnter;
    [SerializeField]
    private GameEvent OnButtonInfoExit;

    [Header("Header")]
    [SerializeField]
    private Text textName;

    [Header("Background")]
    [SerializeField]
    private Image header;
    [SerializeField]
    private Image body;

    [Header("Rotation")]
    [SerializeField]
    private InputField inputRotationX;
    [SerializeField]
    private InputField inputRotationY;

    [Header("Mouse Click Component")]
    [SerializeField]
    private Dropdown dropdownClickType;
    [SerializeField]
    private Dropdown dropdownClickNavigation;
    [SerializeField]
    private GameObject buttonConfigurePopup;

    [Header("Expand/Shrink Component")]
    [SerializeField]
    private Sprite spriteUp;
    [SerializeField]
    private Sprite spriteDown;
    [SerializeField]
    private Image imageToggle;
    [SerializeField]
    private float yExpand;
    [SerializeField]
    private float yShrink;
    [SerializeField]
    private float xRect;
    [SerializeField]
    private RectTransform hotSpotObjRect;
    private VrData.RoomButton roomButton;
    private VrData.RoomInfo roomInfo;
    private VrData.ImageSlidePopup imageSlidePopup;
    private VrData.VideoSlidePopup videoSlidePopup;
    public Vector3 hotspotRotation { get; private set; }
    public HotspotButton hotspotButton { get; private set; }
    private Color defaultColorHeader;
    private Color defaultColorBody;
    [SerializeField]
    private string titleCache;

    private void Awake() {
        defaultColorHeader = header.color;
        defaultColorBody = body.color;
    }

    private void OnEnable() {
        if (roomButton != null) {
            dropdownClickNavigation.ClearOptions();
            dropdownClickNavigation.AddOptions(VrDataHandler.Instance.scenarioNameList);
            dropdownClickNavigation.value = roomButton.roomTargetIndex;
            string roomTargetName = SessionHandler.Instance.
                VrDataRoomList[roomButton.roomTargetIndex].roomName;
            UpdateTitle(roomTargetName);
        }
    }

    public void DeleteHotspotButton() {
        HotspotComponentHandler.Instance.DeleteHotspotPreviewComponent(this);
    }

    public void InitObj(VrData.RoomButton _roomButton, bool isExpand = false) {
        SetAsRoomButton(_roomButton);
        SpawnHotspotButton();
        SetDropdownClick();
        if (isExpand) {
            OnExpand();
        } else {
            OnShrink();
        } 
    }

    public void InitObj(VrData.RoomInfo _roomInfo) {
        SetAsRoomInfo(_roomInfo);
        SpawnHotspotButton();
        SetDropdownClick();
        OnShrink();
    }

    public void InitObj(VrData.ImageSlidePopup _imageSlidePopup) {
        SetAsImageSlidePopup(_imageSlidePopup);
        SpawnHotspotButton();
        SetDropdownClick();
        OnShrink();
    }

    public void InitObj(VrData.VideoSlidePopup _videoSlidePopup) {
        SetAsVideoSlidePopup(_videoSlidePopup);
        SpawnHotspotButton();
        SetDropdownClick();
        OnShrink();
    }

    private void SetDropdownClick() {
        dropdownClickType.ClearOptions();
        dropdownClickType.AddOptions(GetDataSourceTypes());
        dropdownClickType.value = (int)type;

        if (roomButton != null) {
            dropdownClickNavigation.ClearOptions();
            dropdownClickNavigation.AddOptions(VrDataHandler.Instance.scenarioNameList);
            dropdownClickNavigation.value = roomButton.roomTargetIndex;
        }
    }

    private List<string> GetDataSourceTypes() {
        List<string> listString = new List<string>();
        var enumList = Enum.GetValues(typeof(HotspotType)).Cast<HotspotType>().ToList();
        for (int i = 0; i < enumList.Count; i++) {
            listString.Add(GetDataSourceTypes(enumList[i]));
        }
        return listString;
    }

    private string GetDataSourceTypes(HotspotType type) {
        string myString = Enum.GetName(typeof(HotspotType), type);
        return Regex.Replace(Regex.Replace(myString, @"(\P{Ll})(\P{Ll}\p{Ll})", "$1 $2"), @"(\p{Ll})(\P{Ll})", "$1 $2");
    }

    private void SpawnHotspotButton() {
        hotspotButton = HotspotComponentHandler.Instance.SpawnHotspotButton(this);
    }

    private void SetAsRoomButton(VrData.RoomButton _roomButton) {
        roomButton = _roomButton;
        type = HotspotType.Navigation;
        string roomTargetName = SessionHandler.Instance.
            VrDataRoomList[roomButton.roomTargetIndex].roomName;
        UpdateTitle(roomTargetName);
        SetFieldRotation(roomButton.buttonRotation);
        dropdownClickNavigation.gameObject.SetActive(true);
        buttonConfigurePopup.SetActive(false);
    }

    private void SetAsRoomInfo(VrData.RoomInfo _roomInfo) {
        roomButton = null;
        roomInfo = _roomInfo;
        type = HotspotType.TextPopup;
        UpdateTitle(roomInfo.title);
        SetFieldRotation(roomInfo.buttonRotation);
        dropdownClickNavigation.gameObject.SetActive(false);
        buttonConfigurePopup.SetActive(true);
    }

    private void SetAsImageSlidePopup(VrData.ImageSlidePopup _imageSlidePopup) {
        roomButton = null;
        imageSlidePopup = _imageSlidePopup;
        type = HotspotType.ImagePopup;
        UpdateTitle(imageSlidePopup.content.title);
        SetFieldRotation(imageSlidePopup.iconRotation);
        dropdownClickNavigation.gameObject.SetActive(false);
        buttonConfigurePopup.SetActive(true);
    }

    private void SetAsVideoSlidePopup(VrData.VideoSlidePopup _videoSlidePopup) {
        roomButton = null;
        videoSlidePopup = _videoSlidePopup;
        type = HotspotType.VideoPopup;
        UpdateTitle(videoSlidePopup.content.title);
        SetFieldRotation(videoSlidePopup.iconRotation);
        dropdownClickNavigation.gameObject.SetActive(false);
        buttonConfigurePopup.SetActive(true);
    }

    public void UpdateTitle(string title) {
        if (!string.IsNullOrEmpty(title)) {
            if (title.Length > 25) {
                title = title.Substring(0, 20) + "...";
            }
            textName.text = title + " (" + GetDataSourceTypes(type) + ")";
            titleCache = title;
        } else {
            textName.text = GetDataSourceTypes(type);
            titleCache = textName.text;
        }
    }

    public string GetDataTitle() {
        return titleCache;
    }

    public void SetFieldRotation(Vector3 rotation) {
        hotspotRotation = rotation;
        inputRotationX.text = hotspotRotation.x.ToString();
        inputRotationY.text = hotspotRotation.y.ToString();
        switch (type) {
            case HotspotType.Navigation:
            roomButton.buttonRotation = hotspotRotation;
            break;
            case HotspotType.TextPopup:
            roomInfo.buttonRotation = hotspotRotation;
            break;
            case HotspotType.ImagePopup:
            imageSlidePopup.iconRotation = hotspotRotation;
            break;
            case HotspotType.VideoPopup:
            videoSlidePopup.iconRotation = hotspotRotation;
            break;
            default:
            break;
        }
    }

    public void OnUpdateRotation() {
        float deltaX = float.Parse(inputRotationX.text);
        deltaX = deltaX >= 180 ? deltaX - 360 : deltaX;
        deltaX = deltaX <= -180 ? deltaX + 360 : deltaX;

        float deltaY = float.Parse(inputRotationY.text);
        deltaY = deltaY >= 180 ? deltaY - 360 : deltaY;
        deltaY = deltaY <= -180 ? deltaY + 360 : deltaY;

        hotspotRotation = new Vector3(deltaX, deltaY, hotspotRotation.z);

        switch (type) {
            case HotspotType.Navigation:
            roomButton.buttonRotation = hotspotRotation;
            break;
            case HotspotType.TextPopup:
            roomInfo.buttonRotation = hotspotRotation;
            break;
            case HotspotType.ImagePopup:
            imageSlidePopup.iconRotation = hotspotRotation;
            break;
            case HotspotType.VideoPopup:
            videoSlidePopup.iconRotation = hotspotRotation;
            break;
            default:
            break;
        }
        hotspotButton.UpdateRotation();
    }

    public void OnLayoutToggle() {
        bool isExpand = imageToggle.sprite == spriteDown;
        if (isExpand) {
            OnShrink();
        } else {
            OnExpand();
        }
    }

    public void OnDropdownClickNavigationEdit() {
        roomButton.roomTargetIndex = dropdownClickNavigation.value;
        string roomTargetName = SessionHandler.Instance.
                VrDataRoomList[roomButton.roomTargetIndex].roomName;
        UpdateTitle(roomTargetName);
    }

    public void OnDropdownClickTypeEdit() {
        if (type == (HotspotType)dropdownClickType.value) return;
        type = (HotspotType)dropdownClickType.value;
        VrData.RoomComponent selectedRoom = HotspotComponentHandler.Instance.GetSelectRoom();
        switch (type) {
            case HotspotType.Navigation:
            ClearComponentData(selectedRoom);
            VrData.RoomButton newRoomButton = new VrData.RoomButton();
            newRoomButton.buttonRotation = hotspotRotation;
            newRoomButton.roomTargetIndex = 0;
            selectedRoom.roomButton.Add(newRoomButton);
            SetAsRoomButton(newRoomButton);
            break;

            case HotspotType.TextPopup:
            ClearComponentData(selectedRoom);
            VrData.RoomInfo newRoomInfo = new VrData.RoomInfo();
            newRoomInfo.buttonRotation = hotspotRotation;
            selectedRoom.roomInfo.Add(newRoomInfo);
            SetAsRoomInfo(newRoomInfo);
            break;

            case HotspotType.ImagePopup:
            ClearComponentData(selectedRoom);
            VrData.ImageSlidePopup newImageSlidePopup = new VrData.ImageSlidePopup();
            newImageSlidePopup.iconRotation = hotspotRotation;
            selectedRoom.imageSlidePopup.Add(newImageSlidePopup);
            SetAsImageSlidePopup(newImageSlidePopup);
            break;

            case HotspotType.VideoPopup:
            ClearComponentData(selectedRoom);
            VrData.VideoSlidePopup newVideoPopups = new VrData.VideoSlidePopup();
            newVideoPopups.iconRotation = hotspotRotation;
            selectedRoom.videoSlidePopup.Add(newVideoPopups);
            SetAsVideoSlidePopup(newVideoPopups);
            break;
            default:
            break;
        }
        hotspotButton.UpdateSprite(textName.text);
    }

    private void ClearComponentData(VrData.RoomComponent selectedRoom) {
        if (selectedRoom.roomButton.Contains(roomButton)) {
            selectedRoom.roomButton.Remove(roomButton);
            roomButton = null;
        }
        if (selectedRoom.roomInfo.Contains(roomInfo)) {
            selectedRoom.roomInfo.Remove(roomInfo);
            roomInfo = null;
        }
        if (selectedRoom.imageSlidePopup.Contains(imageSlidePopup)) {
            selectedRoom.imageSlidePopup.Remove(imageSlidePopup);
            roomInfo = null;
        }
        if (selectedRoom.videoSlidePopup.Contains(videoSlidePopup)) {
            selectedRoom.videoSlidePopup.Remove(videoSlidePopup);
            roomInfo = null;
        }
    }

    private void OnExpand() {
        imageToggle.sprite = spriteDown;
        hotSpotObjRect.sizeDelta = new Vector2(xRect, yExpand);
        HotspotComponentHandler.Instance.RefreshContentRect();
    }

    private void OnShrink() {
        imageToggle.sprite = spriteUp;
        hotSpotObjRect.sizeDelta = new Vector2(xRect, yShrink);
        HotspotComponentHandler.Instance.RefreshContentRect();
    }

    public void SelectHotspot() {
        header.color = defaultColorHeader;
        body.color = defaultColorBody;
        hotspotButton.SelectHotspot();
        HotspotComponentHandler.Instance.SelectHospot(this);
    }

    public void DeselectHotspot() {
        header.color = Color.clear;
        body.color = Color.clear;
        hotspotButton.DeselectHotspot();
    }

    public void InteractHotspot(HotspotButton hotspotButton) {
        switch (type) {
            case HotspotType.Navigation:
            SceneListHandler.Instance.GetThumbnailByIndex(roomButton.roomTargetIndex).SelectScenario();
            break;
            case HotspotType.TextPopup:
            hotspotButton.OpenRoomInfo(roomInfo);
            break;
            case HotspotType.ImagePopup:
            hotspotButton.OpenImage(imageSlidePopup);
            break;
            case HotspotType.VideoPopup:
            hotspotButton.OpenVideo(videoSlidePopup);
            break;
            default:
            break;
        }
    }

    public void ConfigurePopup() {
        StaticData.currentHotspotObj = this;
        switch (type) {
            case HotspotType.TextPopup:
            ConfigRoomInfoPopup.Instance.OpenConfigure(roomInfo);
            break;
            case HotspotType.ImagePopup:
            ConfigImagePopup.Instance.OpenConfigure(imageSlidePopup);
            break;
            case HotspotType.VideoPopup:
            ConfigVideoPopup.Instance.OpenConfigure(videoSlidePopup);
            break;
            default:
            break;
        }
    }

    public void ConfirmDeleteHotspot() {
        ConfirmationHandler.Instance.ActivePanel("Delete hotspot?", DeleteHotspot, null, false);
    }

    private void DeleteHotspot() {
        switch (type) {
            case HotspotType.Navigation:
            HotspotComponentHandler.Instance.DeleteHostpot(this, roomButton);
            break;
            case HotspotType.TextPopup:
            HotspotComponentHandler.Instance.DeleteHostpot(this, roomInfo);
            break;
            case HotspotType.ImagePopup:
            HotspotComponentHandler.Instance.DeleteHostpot(this, imageSlidePopup);
            break;
            case HotspotType.VideoPopup:
            HotspotComponentHandler.Instance.DeleteHostpot(this, videoSlidePopup);
            break;
            default:
            break;
        }
    }

    public void ActiveInfo(bool isActive) {
        if (isActive) {
            StaticData.helpIndexCode = 0;
            StaticData.currentButtonTransform = buttonInfo.transform;
            OnButtonInfoEnter.Raise();
        } else {
            OnButtonInfoExit.Raise();
        }
    }

    public HotspotType GetHotspotType() {
        return type;
    }
}
