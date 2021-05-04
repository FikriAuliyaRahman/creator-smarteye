using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HotspotComponentHandler : MonoBehaviour {
    [Header("Hotspot Component")]
    [SerializeField]
    private RectTransform hotspotComponentContent;
    [SerializeField]
    private ObjectPool hotspotPool;
    [SerializeField]
    private Transform hotspotButtonContent;
    [SerializeField]
    private ObjectPool hotspotButtonPool;

    [Header("Player & Camera Transform")]
    [SerializeField]
    private Transform playerTransform;
    [SerializeField]
    private Transform camTransform;

    private VrData.RoomComponent selectedRoom;
    private SceneThumbnail currentSceneThumbnail;
    private HotspotObj currentHotspotObj;

    public static HotspotComponentHandler Instance { get; private set; }

    private void Awake() {
        if (Instance == null) {
            Instance = this;
        } else {
            Destroy(this);
        }
    }

    private void OnEnable() {
        StartCoroutine(OnEnableCo());
    }

    private IEnumerator OnEnableCo() {
        yield return new WaitForEndOfFrame();
        SceneListHandler.Instance.OnSelectThumbnail += OnSelectThumbnail;
    }

    private void OnDisable() {
        SceneListHandler.Instance.OnSelectThumbnail -= OnSelectThumbnail;
    }

    public void OnSelectThumbnail(SceneThumbnail sceneThumbnail) {
        currentSceneThumbnail = sceneThumbnail;
        selectedRoom = currentSceneThumbnail.GetVrRoom();
        currentHotspotObj = null;
        SpawnAllHotspotObj();
    }

    public void RefreshContentRect() {
        LayoutRebuilder.ForceRebuildLayoutImmediate(hotspotComponentContent);
    }

    public void SpawnAllHotspotObj() {
        ResetAllHotspotObj();
        for (int i = 0; i < selectedRoom.roomButton.Count; i++) {
            SpawnHotspotObj(selectedRoom.roomButton[i]);
        }
        for (int i = 0; i < selectedRoom.roomInfo.Count; i++) {
            SpawnHotspotObj(selectedRoom.roomInfo[i]);
        }
        for (int i = 0; i < selectedRoom.imageSlidePopup.Count; i++) {
            SpawnHotspotObj(selectedRoom.imageSlidePopup[i]);
        }
        for (int i = 0; i < selectedRoom.videoSlidePopup.Count; i++) {
            SpawnHotspotObj(selectedRoom.videoSlidePopup[i]);
        }
    }

    public void AddNewHotspot() {
        VrData.RoomButton newRoomButton = new VrData.RoomButton();
        newRoomButton.buttonRotation = GetButtonRotationByCamera();
        newRoomButton.roomTargetIndex = 0;
        selectedRoom.roomButton.Add(newRoomButton);
        SpawnHotspotObj(newRoomButton, true);
    }

    private Vector3 GetButtonRotationByCamera() {
        float deltaX = camTransform.eulerAngles.x - selectedRoom.roomRotation.x;
        deltaX = deltaX >= 180 ? deltaX - 360 : deltaX;
        deltaX = deltaX <= -180 ? deltaX + 360 : deltaX;
        float deltaY = playerTransform.eulerAngles.y - selectedRoom.roomRotation.y;
        deltaY = deltaY >= 180 ? deltaY - 360 : deltaY;
        deltaY = deltaY <= -180 ? deltaY + 360 : deltaY;
        return new Vector3(deltaX, deltaY, 0);
    }

    private void SpawnHotspotObj(VrData.RoomButton roomButton, bool isSelect = false) {
        GameObject g = hotspotPool.GetObjectFromPool();
        Transform gT = g.transform;
        gT.SetParent(hotspotComponentContent);
        gT.localScale = Vector3.one;
        gT.SetAsLastSibling();
        HotspotObj hotspotObj = gT.GetComponent<HotspotObj>();
        hotspotObj.InitObj(roomButton);
        if (isSelect) {
            hotspotObj.SelectHotspot();
        } else {
            hotspotObj.DeselectHotspot();
        }
    }

    private void SpawnHotspotObj(VrData.RoomInfo roomInfo, bool isSelect = false) {
        GameObject g = hotspotPool.GetObjectFromPool();
        Transform gT = g.transform;
        gT.SetParent(hotspotComponentContent);
        gT.localScale = Vector3.one;
        gT.SetAsLastSibling();
        HotspotObj hotspotObj = gT.GetComponent<HotspotObj>();
        hotspotObj.InitObj(roomInfo);
        if (isSelect) {
            hotspotObj.SelectHotspot();
        } else {
            hotspotObj.DeselectHotspot();
        }
    }

    private void SpawnHotspotObj(VrData.ImageSlidePopup imageSlidePopup, bool isSelect = false) {
        GameObject g = hotspotPool.GetObjectFromPool();
        Transform gT = g.transform;
        gT.SetParent(hotspotComponentContent);
        gT.localScale = Vector3.one;
        gT.SetAsLastSibling();
        HotspotObj hotspotObj = gT.GetComponent<HotspotObj>();
        hotspotObj.InitObj(imageSlidePopup);
        if (isSelect) {
            hotspotObj.SelectHotspot();
        } else {
            hotspotObj.DeselectHotspot();
        }
    }

    private void SpawnHotspotObj(VrData.VideoSlidePopup videoSlidePopup, bool isSelect = false) {
        GameObject g = hotspotPool.GetObjectFromPool();
        Transform gT = g.transform;
        gT.SetParent(hotspotComponentContent);
        gT.localScale = Vector3.one;
        gT.SetAsLastSibling();
        HotspotObj hotspotObj = gT.GetComponent<HotspotObj>();
        hotspotObj.InitObj(videoSlidePopup);
        if (isSelect) {
            hotspotObj.SelectHotspot();
        } else {
            hotspotObj.DeselectHotspot();
        }
    }

    public HotspotButton SpawnHotspotButton(HotspotObj hotspotObj) {
        GameObject g = hotspotButtonPool.GetObjectFromPool();
        Transform gT = g.transform;
        gT.SetParent(hotspotButtonContent);
        gT.localScale = Vector3.one;
        gT.localPosition = Vector3.zero;
        gT.SetAsLastSibling();
        HotspotButton hotspoButtontObj = gT.GetComponent<HotspotButton>();
        hotspoButtontObj.InitObj(hotspotObj);
        return hotspoButtontObj;
    }

    public void DeleteHotspotPreviewComponent(HotspotObj hotspotObj) {
        hotspotButtonPool.AddObjectToPool(hotspotObj.hotspotButton.gameObject);
    }

    private void ResetAllHotspotObj() {
        HotspotObj[] objs = hotspotComponentContent.GetComponentsInChildren<HotspotObj>();
        for (int i = 0; i < objs.Length; i++) {
            objs[i].DeleteHotspotButton();
            hotspotPool.AddObjectToPool(objs[i].gameObject);
        }
    }

    public void SelectHospot(HotspotObj hotspotObj) {
        if (currentHotspotObj == hotspotObj)
            return;
        if (currentHotspotObj != null)
            currentHotspotObj.DeselectHotspot();
        currentHotspotObj = hotspotObj;
    }

    public void DeleteHostpot(HotspotObj hotspotObj, VrData.RoomButton roomButton) {
        selectedRoom.roomButton.Remove(roomButton);
        hotspotObj.DeleteHotspotButton();
        hotspotPool.AddObjectToPool(hotspotObj.gameObject);
    }

    public void DeleteHostpot(HotspotObj hotspotObj, VrData.RoomInfo roomInfo) {
        selectedRoom.roomInfo.Remove(roomInfo);
        hotspotObj.DeleteHotspotButton();
        hotspotPool.AddObjectToPool(hotspotObj.gameObject);
    }

    public void DeleteHostpot(HotspotObj hotspotObj, VrData.ImageSlidePopup imageSlidePopup) {
        selectedRoom.imageSlidePopup.Remove(imageSlidePopup);
        hotspotObj.DeleteHotspotButton();
        hotspotPool.AddObjectToPool(hotspotObj.gameObject);
    }

    public void DeleteHostpot(HotspotObj hotspotObj, VrData.VideoSlidePopup videoPopups) {
        selectedRoom.videoSlidePopup.Remove(videoPopups);
        hotspotObj.DeleteHotspotButton();
        hotspotPool.AddObjectToPool(hotspotObj.gameObject);
    }

    public VrData.RoomComponent GetSelectRoom() {
        return selectedRoom;
    }
}
