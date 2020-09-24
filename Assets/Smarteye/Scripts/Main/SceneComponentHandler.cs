using Crosstales.FB.Demo;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

public class SceneComponentHandler : MonoBehaviour
{
    [Header("Input")]
    [SerializeField]
    private InputField inputImageUrl;
    [SerializeField]
    private InputField inputName;
    [SerializeField]
    private InputField inputDescription;
    [SerializeField]
    private InputField inputViewPointY;

    [Header("Audio Component")]
    [SerializeField]
    private AudioComponentObj audioComponentObj;

    [Header ("Other")]
    [SerializeField]
    private Transform playerTransform;
    [SerializeField]
    private GameObject content;
    [SerializeField]
    private GameObject noScenario;

    private VrData.RoomComponent selectedRoom;
    private SceneThumbnail currentSceneThumbnail;

    public static SceneComponentHandler Instance { get; private set; }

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
        SetInput();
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

    public void RefreshScenePanel() {
        List<VrData.RoomComponent> sceneList = SessionHandler.Instance.VrDataRoomList;
        bool isHavingScene = sceneList.Count > 0;
        content.SetActive(isHavingScene);
        noScenario.SetActive(!isHavingScene);
    }

    private void SetInput() {
        string imageUrl = Path.Combine(StaticUrl.imageFolderPath, selectedRoom.roomTexture);
        imageUrl = "..." + imageUrl.Substring(imageUrl.Length - 25);
        inputImageUrl.text = imageUrl;
        inputName.text = selectedRoom.roomName;
        inputDescription.text = selectedRoom.roomDescription;
        inputViewPointY.text = selectedRoom.roomRotation.y.ToString();
        SetAudioComponent();
    }

    public void OnUpdateReplaceImage() {
        string imageUrl = Path.Combine(StaticUrl.imageFolderPath, selectedRoom.roomTexture);
        imageUrl = "..." + imageUrl.Substring(imageUrl.Length - 25);
        inputImageUrl.text = imageUrl;
        currentSceneThumbnail.RefrestThumbnail();
    }

    public void OnUpdateSceneName() {
        selectedRoom.roomName = inputName.text;
        currentSceneThumbnail.RefrestTextFooter();
        VrDataHandler.Instance.SetScenarioNameList();
    }

    public void OnValueChangedSceneName() {
        CheckDigitLetterSpaceCharacter(inputName);
    }

    public void OnUpdateSceneDescription() {
        selectedRoom.roomDescription = inputDescription.text;
    }

    public void OnValueChangedSceneDescription() {
        CheckDigitLetterSpaceCharacter(inputDescription);
    }

    public void OnUpdateViewPointY() {
        float deltaY = float.Parse(inputViewPointY.text);
        deltaY = deltaY >= 180 ? deltaY - 360 : deltaY;
        deltaY = deltaY <= -180 ? deltaY + 360 : deltaY;
        selectedRoom.roomRotation.y = deltaY;

        SphereEditModeHandler.Instance.SetRoomRotation();
    }

    public void SetFromCurrentView() {
        float deltaY = selectedRoom.roomRotation.y - playerTransform.eulerAngles.y;
        deltaY = deltaY >= 180 ? deltaY - 360 : deltaY;
        deltaY = deltaY <= -180 ? deltaY + 360 : deltaY;
        selectedRoom.roomRotation.y = deltaY;

        inputViewPointY.text = selectedRoom.roomRotation.y.ToString();
        playerTransform.rotation = Quaternion.identity;
        SphereEditModeHandler.Instance.SetRoomRotation();
    }

    public void ConfirmSceneSetFirst() {
        if (VrDataHandler.Instance.GetIndexByVRRoom(selectedRoom) != 0) {
            ConfirmationHandler.Instance.ActivePanel("Set as first scene?", SceneSetFirst);
        }
    }

    private void SceneSetFirst() {
        VrDataHandler.Instance.SetAsFirstScenario(VrDataHandler.Instance.GetIndexByVRRoom(selectedRoom));
    }

    public void ConfirmSceneDelete() {
        ConfirmationHandler.Instance.ActivePanel("Delete scene " + selectedRoom.roomName +
            "?\nThis project will be auto saved", SceneDelete, null, false);
    }

    private void SceneDelete() {
        VrDataHandler.Instance.DeleteRoomComponentByIndex(VrDataHandler.Instance.GetIndexByVRRoom(selectedRoom));
    }

    public void ConfirmSceneDuplicate() {
        ConfirmationHandler.Instance.ActivePanel("Duplicate scene " + selectedRoom.roomName +
            "?\nThis project will be auto saved", SceneDuplicate, null);
    }

    private void SceneDuplicate() {
        SceneListHandler.Instance.SetDuplicateScene(selectedRoom);
    }

    public void ConfirmSceneEditPicture() {
        ConfirmationHandler.Instance.ActivePanel("Change the picture of scene " + selectedRoom.roomName +
            "?", OpenSceneEditPicture);
    }

    private void OpenSceneEditPicture() {
        string imageFolderUrl = Path.GetDirectoryName(Path.Combine(StaticUrl.imageFolderPath, selectedRoom.roomTexture));
        FileManager.Instance.OpenFile(FileType.image_video, VrDataHandler.Instance.ReplaceImageFile, imageFolderUrl);
    }

    public void AddAudio() {
        AudioLibraryHandler.Instance.OpenLibrary(AddAudioDone);
    }

    public void RemoveAudio() {
        selectedRoom.roomAudio = "";
        SetAudioComponent();
    }

    private void AddAudioDone(string fileName) {
        selectedRoom.roomAudio = fileName;
        SetAudioComponent();
    }

    private void SetAudioComponent() {
        audioComponentObj.InitObj(AudioLibraryHandler.Instance.GetAudioFileByName(selectedRoom.roomAudio));
        audioComponentObj.StopAudio();
    }

    private void CheckDigitLetterSpaceCharacter(InputField inputField) {
        if (inputField.text.Length > 0) {
            char c = inputField.text[inputField.text.Length - 1];
            if (char.IsDigit(c) || char.IsLetter(c) || char.IsWhiteSpace(c)) {
                return;
            } else {
                CullLastChar(inputField);
            }
        }
    }

    private void CullLastChar(InputField inputField) {
        inputField.text = inputField.text.Substring(0, inputField.text.Length - 1);
    }
}
