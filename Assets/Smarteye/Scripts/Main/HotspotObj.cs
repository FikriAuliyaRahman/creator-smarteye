using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public enum HotspotType {
    Navigation,
    Popup
}

public class HotspotObj : MonoBehaviour
{
    [SerializeField]
    private HotspotType type;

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
    private Dropdown dropdownClikType;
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
    public Vector3 hotspotRotation { get; private set; }
    public HotspotButton hotspotButton { get; private set; }
    private Color defaultColorHeader;
    private Color defaultColorBody;

    private void Awake() {
        defaultColorHeader = header.color;
        defaultColorBody = body.color;
    }

    private void OnEnable() {
        if (roomButton != null) {
            dropdownClickNavigation.ClearOptions();
            dropdownClickNavigation.AddOptions(VrDataHandler.Instance.scenarioNameList);
            dropdownClickNavigation.value = roomButton.roomTargetIndex;
        }
    }

    public void DeleteHotspotButton() {
        HotspotComponentHandler.Instance.DeleteHotspotPreviewComponent(this);
    }

    public void InitObj(VrData.RoomButton _roomButton) {
        SetAsRoomButton(_roomButton);
        SpawnHotspotButton();
        SetDropdownClick();
        OnShrink();
    }

    public void InitObj(VrData.RoomInfo _roomInfo) {
        SetAsRoomInfo(_roomInfo);
        SpawnHotspotButton();
        SetDropdownClick();
        OnShrink();
    }

    private void SetDropdownClick() {
        dropdownClikType.ClearOptions();
        dropdownClikType.AddOptions(GetDataSourceTypes());
        dropdownClikType.value = (int)type;

        if (roomButton != null) {
            dropdownClickNavigation.ClearOptions();
            dropdownClickNavigation.AddOptions(VrDataHandler.Instance.scenarioNameList);
            dropdownClickNavigation.value = roomButton.roomTargetIndex;
        }
    }

    private List<string> GetDataSourceTypes() {
        List<string> listString = Enum.GetNames(typeof(HotspotType)).ToList();
        return listString;
    }

    private void SpawnHotspotButton() {
        hotspotButton = HotspotComponentHandler.Instance.SpawnHotspotButton(this);
    }

    private void SetAsRoomButton(VrData.RoomButton _roomButton) {
        roomButton = _roomButton;
        type = HotspotType.Navigation;
        textName.text = "Navigation";
        SetFieldRotation(roomButton.buttonRotation);
        dropdownClickNavigation.gameObject.SetActive(true);
        buttonConfigurePopup.SetActive(false);
    }

    private void SetAsRoomInfo(VrData.RoomInfo _roomInfo) {
        roomInfo = _roomInfo;
        type = HotspotType.Popup;
        textName.text = "Popup";
        SetFieldRotation(roomInfo.buttonRotation);
        dropdownClickNavigation.gameObject.SetActive(false);
        buttonConfigurePopup.SetActive(true);
    }

    private void SetFieldRotation(Vector3 rotation) {
        hotspotRotation = rotation;
        inputRotationX.text = hotspotRotation.x.ToString();
        inputRotationY.text = hotspotRotation.y.ToString();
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
            case HotspotType.Popup:
            roomInfo.buttonRotation = hotspotRotation;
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
    }

    public void OnDropdownClickTypeEdit() {
        if (type == (HotspotType)dropdownClikType.value) return;
        type = (HotspotType)dropdownClikType.value;
        VrData.RoomComponent selectedRoom = HotspotComponentHandler.Instance.GetSelectRoom();
        switch (type) {
            case HotspotType.Navigation:
            if (selectedRoom.roomInfo.Contains(roomInfo)) {
                selectedRoom.roomInfo.Remove(roomInfo);
                roomInfo = null;
            }
            VrData.RoomButton newRoomButton = new VrData.RoomButton();
            newRoomButton.buttonRotation = hotspotRotation;
            newRoomButton.roomTargetIndex = 0;
            selectedRoom.roomButton.Add(newRoomButton);
            SetAsRoomButton(newRoomButton);
            break;

            case HotspotType.Popup:
            if (selectedRoom.roomButton.Contains(roomButton)) {
                selectedRoom.roomButton.Remove(roomButton);
                roomButton = null;
            }
            VrData.RoomInfo newRoomInfo = new VrData.RoomInfo();
            newRoomInfo.buttonRotation = hotspotRotation;
            selectedRoom.roomInfo.Add(newRoomInfo);
            SetAsRoomInfo(newRoomInfo);
            break;
            default:
            break;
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
            SceneComponentHandler.Instance.PlayAudioPreview();
            break;
            case HotspotType.Popup:
            hotspotButton.OpenRoomInfo(roomInfo);
            break;
            default:
            break;
        }
    }

    public void ConfigurePopup() {
        ConfigurePopupHandler.Instance.OpenConfigure(roomInfo);
    }

    public void ConfirmDeleteHotspot() {
        ConfirmationHandler.Instance.ActivePanel("Delete hotspot?", DeleteHotspot, null, false);
    }

    private void DeleteHotspot() {
        switch (type) {
            case HotspotType.Navigation:
            HotspotComponentHandler.Instance.DeleteHostpot(this, roomButton);
            break;
            case HotspotType.Popup:
            HotspotComponentHandler.Instance.DeleteHostpot(this, roomInfo);
            break;
            default:
            break;
        }
    }
}
