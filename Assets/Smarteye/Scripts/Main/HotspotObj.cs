using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public enum HotspotType {
    navigation,
    popup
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

    [Header("Navigation")]
    [SerializeField]
    private Dropdown dropdownNavigation;

    [Header("Toggle Mouse Click")]
    [SerializeField]
    private Toggle toggleClickNavigation;
    [SerializeField]
    private Toggle toggleClickPopup;
    [SerializeField]
    private Toggle toggleClickAudio;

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
        if (roomButton != null) SetDropdownNavigation();
    }

    public void DeleteHotspotButton() {
        HotspotComponentHandler.Instance.DeleteHotspotPreviewComponent(this);
    }

    public void InitObj(VrData.RoomButton _roomButton) {
        roomButton = _roomButton;
        SetAsRoomButton();
        SpawnHotspotButton();
        SetDropdownNavigation();
        OnShrink();
    }

    private void SetDropdownNavigation() {
        dropdownNavigation.ClearOptions();
        dropdownNavigation.AddOptions(VrDataHandler.Instance.scenarioNameList);
        dropdownNavigation.value = roomButton.roomTargetIndex;
    }

    private void SpawnHotspotButton() {
        hotspotButton = HotspotComponentHandler.Instance.SpawnHotspotButton(this);
    }

    private void SetAsRoomButton() {
        type = HotspotType.navigation;
        textName.text = "Navigation";
        toggleClickNavigation.isOn = true;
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
            case HotspotType.navigation:
            roomButton.buttonRotation = hotspotRotation;
            break;
            case HotspotType.popup:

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
        roomButton.roomTargetIndex = dropdownNavigation.value;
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
}
