using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public enum HotspotType {
    None,
    Navigation,
    Popup,
    Audio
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
    public Vector3 hotspotRotation { get; private set; }
    public HotspotButton hotspotButton { get; private set; }
    private Color defaultColorHeader;
    private Color defaultColorBody;

    private void Awake() {
        defaultColorHeader = header.color;
        defaultColorBody = body.color;
    }

    private void OnEnable() {
        if (roomButton != null) SetDropdownClick();
    }

    public void DeleteHotspotButton() {
        HotspotComponentHandler.Instance.DeleteHotspotPreviewComponent(this);
    }

    public void InitObj(VrData.RoomButton _roomButton) {
        roomButton = _roomButton;
        SetAsRoomButton();
        SpawnHotspotButton();
        SetDropdownClick();
        OnShrink();
    }

    private void SetDropdownClick() {
        dropdownClikType.ClearOptions();
        dropdownClikType.AddOptions(GetDataSourceTypes());
        dropdownClikType.value = (int)type;

        dropdownClickNavigation.ClearOptions();
        dropdownClickNavigation.AddOptions(VrDataHandler.Instance.scenarioNameList);
        dropdownClickNavigation.value = roomButton.roomTargetIndex;
    }

    private List<string> GetDataSourceTypes() {
        List<string> listString = Enum.GetNames(typeof(HotspotType)).ToList();
        return listString;
    }

    private void SpawnHotspotButton() {
        hotspotButton = HotspotComponentHandler.Instance.SpawnHotspotButton(this);
    }

    private void SetAsRoomButton() {
        type = HotspotType.Navigation;
        textName.text = "Navigation";
        dropdownClikType.value = (int)type;
        SetFieldRotation(roomButton.buttonRotation);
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
            case HotspotType.None:

            break;
            case HotspotType.Navigation:
            roomButton.buttonRotation = hotspotRotation;
            break;
            case HotspotType.Popup:

            break;
            case HotspotType.Audio:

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

    public void OnDropdownNavigationEdit() {
        roomButton.roomTargetIndex = dropdownClickNavigation.value;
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

    public void ConfirmDeleteHotspot() {
        ConfirmationHandler.Instance.ActivePanel("Delete hotspot?", DeleteHotspot, null, false);
    }

    private void DeleteHotspot() {
        switch (type) {
            case HotspotType.None:

            break;
            case HotspotType.Navigation:
            HotspotComponentHandler.Instance.DeleteHostpot(this, roomButton);
            break;
            case HotspotType.Popup:

            break;
            case HotspotType.Audio:

            break;
            default:
            break;
        }
    }
}
