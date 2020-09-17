using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SceneComponentHandler : MonoBehaviour
{
    [Header("Input")]
    [SerializeField]
    private InputField inputName;
    [SerializeField]
    private InputField inputViewPointY;

    [Header ("Other")]
    [SerializeField]
    private Transform playerTransform;
    [SerializeField]
    private GameObject content;
    [SerializeField]
    private GameObject noScenario;
    private SceneThumbnail currentSelectedThumbnail;
    private VrData.RoomComponent room;
    public static SceneComponentHandler Instance { get; private set; }

    private void Awake() {
        if (Instance == null) {
            Instance = this;
        } else {
            Destroy(this);
        }
    }

    public void ClearSceneComponent() {
        content.SetActive(false);
        noScenario.SetActive(false);
    }

    public void InitSceneComponent() {
        List<VrData.RoomComponent> sceneList = SessionHandler.Instance.VrDataRoomList;
        bool isHavingScene = sceneList.Count > 0;
        content.SetActive(isHavingScene);
        noScenario.SetActive(!isHavingScene);
        if (isHavingScene) {
            SceneThumbnail thumbnail = SceneListHandler.Instance.GetThumbnailByVrRoom(sceneList[0]);
            thumbnail.SelectScenario();
        }
    }

    public void SelectThumbnail(SceneThumbnail thumbnail) {
        if(currentSelectedThumbnail != null)
            currentSelectedThumbnail.DeselectScenario();
        currentSelectedThumbnail = thumbnail;
        room = currentSelectedThumbnail.GetVrRoom();
        SetInput();
    }

    private void SetInput() {
        inputName.text = room.roomName;
        inputViewPointY.text = room.roomRotation.y.ToString();
    }

    public void OnUpdateSceneName() {
        room.roomName = inputName.text;
        currentSelectedThumbnail.RefrestTextFooter();
    }

    public void OnUpdateViewPointY() {
        float deltaY = float.Parse(inputViewPointY.text);
        deltaY = deltaY >= 180 ? deltaY - 360 : deltaY;
        deltaY = deltaY <= -180 ? deltaY + 360 : deltaY;
        room.roomRotation.y = deltaY;

        SphereEditModeHandler.Instance.SetRoomRotation();
    }

    public void SetFromCurrentView() {
        float deltaY = room.roomRotation.y - playerTransform.eulerAngles.y;
        deltaY = deltaY >= 180 ? deltaY - 360 : deltaY;
        deltaY = deltaY <= -180 ? deltaY + 360 : deltaY;
        room.roomRotation.y = deltaY;

        inputViewPointY.text = room.roomRotation.y.ToString();
        playerTransform.rotation = Quaternion.identity;
        SphereEditModeHandler.Instance.SetRoomRotation();
    }
}
