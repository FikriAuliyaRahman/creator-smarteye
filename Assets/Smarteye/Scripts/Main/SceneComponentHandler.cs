using Crosstales.FB.Demo;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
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
    private InputField inputImageMapUrl;
    [SerializeField]
    private InputField inputViewPointY;
    [SerializeField]
    private InputField inputOrder;

    [Header("Audio Component")]
    [SerializeField]
    private ObjectPool audioComponentPool;
    [SerializeField]
    private Transform audioComponentContent;

    [Header("Map")]
    [SerializeField]
    private AspectRatioFitter mapAspectRatioFitter;
    [SerializeField]
    private RawImage mapRawImage;

    [Header ("Other")]
    [SerializeField]
    private Transform playerTransform;
    [SerializeField]
    private GameObject content;
    [SerializeField]
    private GameObject noScenario;
    [SerializeField]
    private RectTransform bodyContent;
    [SerializeField]
    private RectTransform inputAudioContent;
    [SerializeField]
    private Transform buttonInfo;
    [SerializeField]
    private GameEvent OnButtonInfoEnter;
    [SerializeField]
    private GameEvent OnButtonInfoExit;

    private List<AudioSource> audioSourceList = new List<AudioSource>();
    private VrData.RoomComponent selectedRoom;
    private SceneThumbnail currentSceneThumbnail;
    public bool isPreview;

    public static SceneComponentHandler Instance { get; private set; }

    private void Awake() {
        if (Instance == null) {
            Instance = this;
        } else {
            Destroy(this);
        }
    }

    public void ResetAllData() {
        audioSourceList.Clear();
        currentSceneThumbnail = null;
        selectedRoom = null;
    }

    public void OnPreview() {
        isPreview = true;
        PlayAudioPreview();
        SetMap();
    }

    public void OnMain() {
        isPreview = false;
        StopAudioPreview();
    }

    public void OnSelectThumbnail() {
        currentSceneThumbnail = StaticData.currentSceneThumbnail;
        selectedRoom = currentSceneThumbnail.GetVrRoom();
        if (!isPreview) {
            playerTransform.rotation = Quaternion.identity;
        } else {
            PlayAudioPreview();
            SetMap();
        }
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
        if (string.IsNullOrEmpty(selectedRoom.roomTexture))
        {
            inputImageUrl.text = "";
        }
        else
        {
            string imageUrl = $"{StaticUrl.projectPath}{selectedRoom.roomTexture}";
            if (imageUrl.Length > 30)
            {
                imageUrl = "..." + imageUrl.Substring(imageUrl.Length - 25);
            }
            inputImageUrl.text = imageUrl;
        }

        if (string.IsNullOrEmpty(selectedRoom.roomMapTexture))
        {
            inputImageMapUrl.text = "";
        } else
        {
            string imageMapUrl = $"{StaticUrl.projectPath}{selectedRoom.roomMapTexture}";
            if (imageMapUrl.Length > 30)
            {
                imageMapUrl = "..." + imageMapUrl.Substring(imageMapUrl.Length - 25);
            }
            inputImageMapUrl.text = imageMapUrl;
        }

        inputViewPointY.text = selectedRoom.roomRotation.y.ToString();
        int currentSceneOrder = VrDataHandler.Instance.GetIndexByVRRoom(selectedRoom) + 1;
        inputOrder.text = currentSceneOrder.ToString();
        SetAudioComponent();
    }

    public void OnUpdateReplaceImage() {
        string imageUrl = $"{StaticUrl.projectPath}{selectedRoom.roomTexture}";
        if (imageUrl.Length > 30) {
            imageUrl = "..." + imageUrl.Substring(imageUrl.Length - 25);
        }
        inputImageUrl.text = imageUrl;
        currentSceneThumbnail.RefrestThumbnail();
    }

    public void OnUpdateMapImage()
    {
        string imageMapUrl = $"{StaticUrl.projectPath}{selectedRoom.roomMapTexture}";
        if (imageMapUrl.Length > 30)
        {
            imageMapUrl = "..." + imageMapUrl.Substring(imageMapUrl.Length - 25);
        }
        inputImageMapUrl.text = imageMapUrl;
    }

    public void OnUpdateSceneName() {
        selectedRoom.roomName = SetAvailableSceneName(inputName.text);
        currentSceneThumbnail.RefrestTextFooter();
        VrDataHandler.Instance.SetScenarioNameList();
    }

    public void OnValueChangedSceneName() {
        //CheckDigitLetterSpaceCharacter(inputName);
    }

    public void OnUpdateSceneDescription() {
        selectedRoom.roomDescription = inputDescription.text;
    }

    public void OnValueChangedSceneDescription() {
        //CheckDigitLetterSpaceCharacter(inputDescription);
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

    public void ConfirmSceneOrder()
    {
        int newInput = int.Parse(inputOrder.text) - 1;
        if (newInput <= SessionHandler.Instance.VrDataRoomList.Count && newInput >= 0)
        {
            ConfirmationHandler.Instance.ActivePanel($"Set scene order to {newInput + 1}?", delegate { SceneSetOrder(newInput); });
        } else
        {
            int currentSceneOrder = VrDataHandler.Instance.GetIndexByVRRoom(selectedRoom) + 1;
            inputOrder.text = currentSceneOrder.ToString();
            if(newInput < 0)
            {
                MessageHandler.Instance.ActivePanel($"Order number must above 0");
            }
            else
            {
                MessageHandler.Instance.ActivePanel($"Order number must below total scenes count");
            }
        }
    }

    private void SceneSetOrder(int newIndex)
    {
        VrDataHandler.Instance.SetOrderScenario(VrDataHandler.Instance.GetIndexByVRRoom(selectedRoom), newIndex);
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
        string imageFolderUrl = Path.GetDirectoryName($"{StaticUrl.projectPath}{selectedRoom.roomTexture}");
        FileManager.Instance.OpenFile(FileType.image_video, VrDataHandler.Instance.ReplaceImageFile, imageFolderUrl);
    }

    public void ConfirmSceneEditMap()
    {
        ConfirmationHandler.Instance.ActivePanel("Update the map of scene " + selectedRoom.roomName +
            "?", OpenSceneEditMap);
    }

    private void OpenSceneEditMap()
    {
        string imageFolderUrl = Path.GetDirectoryName($"{StaticUrl.projectPath}{selectedRoom.roomMapTexture}");
        FileManager.Instance.OpenFile(FileType.image_video, VrDataHandler.Instance.AddImageMapFile, imageFolderUrl);
    }

    public void AddAudio() {
        AudioLibraryHandler.Instance.OpenLibrary(AddAudioDone);
    }

    public void RemoveAudio(string fileName) {
        VrData.RoomAudio roomAudio = selectedRoom.roomAudio.Find(result => result.url == fileName);
        selectedRoom.roomAudio.Remove(roomAudio);
        SetAudioComponent();
    }

    private void AddAudioDone(string fileName) {
        if(selectedRoom.roomAudio.Exists(result => result.url == fileName)) {
            MessageHandler.Instance.ActivePanel("Audio already exist!");
            return;
        }
        VrData.RoomAudio roomAudio = new VrData.RoomAudio();
        roomAudio.url = fileName;
        roomAudio.volume = 100f;
        roomAudio.isLoop = true;
        selectedRoom.roomAudio.Add(roomAudio);
        SetAudioComponent();
    }

    private void SetAudioComponent() {
        ResetAllAudioComponentObj();
        for (int i = 0; i < selectedRoom.roomAudio.Count; i++) {
            AudioComponentObj audioComponentObj = SpawnAudioComponentButton(selectedRoom.roomAudio[i]);
        }
        StartCoroutine(RebuildAudioLayoutCo());
    }

    public void PlayAudioPreview() {
        StopAudioPreview();
        SpawnAudioPreview();
        for (int i = 0; i < selectedRoom.roomAudio.Count; i++) {
            AudioLibraryHandler.AudioFile audioFile = AudioLibraryHandler.Instance.GetAudioFileByName(selectedRoom.roomAudio[i].url);
            audioSourceList[i].clip = audioFile.clip;
            audioSourceList[i].volume = selectedRoom.roomAudio[i].volume / 100f;
            audioSourceList[i].loop = selectedRoom.roomAudio[i].isLoop;
            audioSourceList[i].Play();
        }
    }

    public void SetMap()
    {
        string imageMapUrl = $"{selectedRoom.roomMapTexture}";
        if (string.IsNullOrEmpty(imageMapUrl))
        {
            mapRawImage.transform.parent.gameObject.SetActive(false);
        } else
        {
            mapRawImage.transform.parent.gameObject.SetActive(true);
            string localFilePath = $"{StaticUrl.projectPath}{imageMapUrl}";
            byte[] fileData;
            Texture2D tex = new Texture2D(4, 4, TextureFormat.ARGB32, false);
            fileData = File.ReadAllBytes(localFilePath);
            tex.LoadImage(fileData);
            mapRawImage.texture = tex;
            mapAspectRatioFitter.aspectRatio = (float)tex.width / (float)tex.height;
        }
    }

    private void SpawnAudioPreview() {
        for (int i = 0; i < selectedRoom.roomAudio.Count; i++) {
            if(audioSourceList.Count < selectedRoom.roomAudio.Count) {
                AudioSource newAudioSource = this.gameObject.AddComponent<AudioSource>();
                audioSourceList.Add(newAudioSource);
            }
        }
    }

    private void StopAudioPreview() {
        for (int i = 0; i < audioSourceList.Count; i++) {
            audioSourceList[i].Stop();
            audioSourceList[i].clip = null;
        }
    }

    private IEnumerator RebuildAudioLayoutCo() {
        yield return new WaitForEndOfFrame();
        LayoutRebuilder.ForceRebuildLayoutImmediate(inputAudioContent);
        LayoutRebuilder.ForceRebuildLayoutImmediate(bodyContent);
    }

    private AudioComponentObj SpawnAudioComponentButton(VrData.RoomAudio audio) {
        GameObject g = audioComponentPool.GetObjectFromPool();
        Transform gT = g.transform;
        gT.SetParent(audioComponentContent);
        gT.localScale = Vector3.one;
        gT.localPosition = Vector3.zero;
        gT.SetAsLastSibling();
        AudioComponentObj audioComponentObj = gT.GetComponent<AudioComponentObj>();
        audioComponentObj.InitObj(audio);
        audioComponentObj.StopAudio();
        return audioComponentObj;
    }

    private void ResetAllAudioComponentObj() {
        AudioComponentObj[] objs = audioComponentContent.GetComponentsInChildren<AudioComponentObj>();
        for (int i = 0; i < objs.Length; i++) {
            audioComponentPool.AddObjectToPool(objs[i].gameObject);
        }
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

    public void ActiveInfo(bool isActive) {
        if (isActive) {
            StaticData.helpIndexCode = 1;
            StaticData.currentButtonTransform = buttonInfo.transform;
            OnButtonInfoEnter.Raise();
        } else {
            OnButtonInfoExit.Raise();
        }
    }

    private string SetAvailableSceneName(string sceneName) {
        string availableName = sceneName;
        int number = 1;
        List<VrData.RoomComponent> sceneList = SessionHandler.Instance.VrDataRoomList;
        while (sceneList.Any(res => res.roomName == availableName)) {
            number += 1;
            availableName = sceneName + " (" + number.ToString() + ")";
        }
        inputName.text = availableName;
        return availableName;
    }
}
