using Crosstales.FB.Demo;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public class SceneListHandler : MonoBehaviour
{
    [SerializeField]
    private ObjectPool sceneRoomPool;
    [SerializeField]
    private Transform sceneListContent;
    [SerializeField]
    private GameEvent OnSelectThumbnail;
    private SceneThumbnail currentSceneThumbnail;

    private string pathImageCache;

    public static SceneListHandler Instance { get; private set; }

    private void Awake() {
        if (Instance == null) {
            Instance = this;
        } else {
            Destroy(this);
        }
    }

    public void ResetAllData() {
        currentSceneThumbnail = null;
    }

    public IEnumerator InitHandler() {
        yield return StartCoroutine(InitSceneThumbnailCo());
    }

    private IEnumerator InitSceneThumbnailCo() {
        List<VrData.RoomComponent> sceneList = SessionHandler.Instance.VrDataRoomList;
        RemoveUnusedVrRoom(sceneList);
        for (int i = 0; i < sceneList.Count; i++) {
            string path = $"{StaticUrl.projectPath}{sceneList[i].roomTexture}";
            ProcessNotifHandler.Instance.ActivePanel("Initializing " + path);
            yield return StartCoroutine(VrDataHandler.Instance.SetTextureCachedByPath(path, sceneList[i].roomTexture));
        }
        SpawnAllSpawnSceneThumbnail();
        SceneComponentHandler.Instance.InitSceneComponent();
        ProcessNotifHandler.Instance.Done();
    }

    private void RemoveUnusedVrRoom(List<VrData.RoomComponent> sceneList) {
        List<VrData.RoomComponent> sceneListToRemove = new List<VrData.RoomComponent>();
        for (int i = 0; i < sceneList.Count; i++) {
            string path = $"{StaticUrl.projectPath}{sceneList[i].roomTexture}";
            if (!File.Exists(path)) {
                sceneListToRemove.Add(sceneList[i]);
            }
        }
        for (int i = 0; i < sceneListToRemove.Count; i++) {
            sceneList.Remove(sceneListToRemove[i]);
        }
        SessionHandler.Instance.WriteVrData();
    }

    public void AddScene() {
        FileManager.Instance.OpenFile(FileType.image_video, AddSceneDone);
    }

    public void AddSceneDone(string url) {
        //ConfirmationHandler.Instance.ActivePanel("Is the following file is a 360 media : " + Path.GetFileName(url) + "?", SetNewScene);
        pathImageCache = url;
        SetNewScene();
    }

    private void SetNewScene() {
        FileInfo fileInfo = new FileInfo(pathImageCache);
        if (fileInfo.Length > 5000000) {
            MessageHandler.Instance.ActivePanel("Max file size is 5MB");
            return;
        }
        VrDataHandler.Instance.CopyImageFile(pathImageCache);
        VrData.RoomComponent newSceneRoom = new VrData.RoomComponent();
        newSceneRoom.roomName = SetAvailableSceneName("New Room");
        string fileName = Path.GetFileName(VrDataHandler.Instance.GetLastSaveImagePath());
        newSceneRoom.roomTexture = $"/{StaticUrl.imageFolder}/{fileName}";
        VrDataHandler.Instance.AddNewScene(newSceneRoom);
        StartCoroutine(SpawnNewSceneThumbnailCoroutine(VrDataHandler.Instance.GetLastSaveImagePath(), newSceneRoom));
        VrDataHandler.Instance.SetScenarioNameList();
    }

    public void SetDuplicateScene(VrData.RoomComponent originalRoom) {
        VrDataHandler.Instance.CopyImageFile($"{StaticUrl.projectPath}{originalRoom.roomTexture}");
        VrData.RoomComponent newSceneRoom = new VrData.RoomComponent(originalRoom);
        string fileName = Path.GetFileName(VrDataHandler.Instance.GetLastSaveImagePath());
        newSceneRoom.roomTexture = $"/{StaticUrl.imageFolder}/{fileName}";
        VrDataHandler.Instance.AddNewScene(newSceneRoom);
        StartCoroutine(SpawnNewSceneThumbnailCoroutine(VrDataHandler.Instance.GetLastSaveImagePath(), newSceneRoom));
        VrDataHandler.Instance.SetScenarioNameList();
    }

    private IEnumerator SpawnNewSceneThumbnailCoroutine(string path, VrData.RoomComponent sceneRoom) {
        ToastMessageHandler.Instance.ActiveToastMessage("processing " + path);
        yield return StartCoroutine(VrDataHandler.Instance.SetTextureCachedByPath(path, sceneRoom.roomTexture));
        ToastMessageHandler.Instance.ActiveToastMessageWithTime("processing " + path + " done", 2f);
        SpawnSceneThumbnail(sceneRoom, true);
        SceneComponentHandler.Instance.RefreshScenePanel();
    }

    private void SpawnSceneThumbnail(VrData.RoomComponent sceneRoom, bool isSelect = false) {
        GameObject g = sceneRoomPool.GetObjectFromPool();
        Transform gTransform = g.transform;
        gTransform.SetParent(sceneListContent);
        gTransform.localScale = Vector3.one;
        gTransform.localPosition = Vector3.zero;
        gTransform.SetAsLastSibling();
        SceneThumbnail sceneThumbnail = gTransform.GetComponent<SceneThumbnail>();
        sceneThumbnail.InitScenarioRoomObj(sceneRoom);
        if (isSelect) {
            sceneThumbnail.SelectScenario();
        } else {
            sceneThumbnail.DeselectScenario();
        }
    }

    public void SpawnAllSpawnSceneThumbnail() {
        ResetAllSpawnSceneThumbnail();
        List<VrData.RoomComponent> sceneList = SessionHandler.Instance.VrDataRoomList;
        for (int i = 0; i < sceneList.Count; i++) {
            SpawnSceneThumbnail(sceneList[i], i == 0);
        }
    }

    public void ResetAllSpawnSceneThumbnail() {
        SceneThumbnail[] list = sceneListContent.GetComponentsInChildren<SceneThumbnail>();
        for (int i = 0; i < list.Length; i++) {
            sceneRoomPool.AddObjectToPool(list[i].gameObject);
        }
    }

    public SceneThumbnail GetThumbnailByVrRoom(VrData.RoomComponent roomComponent) {
        List<SceneThumbnail> list = sceneListContent.GetComponentsInChildren<SceneThumbnail>().ToList();
        return list.Find(result => result.GetVrRoom() == roomComponent);
    }

    public SceneThumbnail GetThumbnailByIndex(int index) {
        List<SceneThumbnail> list = sceneListContent.GetComponentsInChildren<SceneThumbnail>().ToList();
        return list[index];
    }

    public VrData.RoomComponent GetCurrentVrRoom() {
        return currentSceneThumbnail.GetVrRoom();
    }

    public void SelectThumbnail(SceneThumbnail thumbnail) {
        if (currentSceneThumbnail != null)
            currentSceneThumbnail.DeselectScenario();
        currentSceneThumbnail = thumbnail;
        StaticData.currentSceneThumbnail = currentSceneThumbnail;
        OnSelectThumbnail.Raise();
    }

    private string SetAvailableSceneName(string sceneName) {
        string availableName = sceneName;
        int number = 1;
        List<VrData.RoomComponent> sceneList = SessionHandler.Instance.VrDataRoomList;
        while (sceneList.Any(res => res.roomName == availableName)) {
            number += 1;
            availableName = sceneName + " (" + number.ToString() + ")";
        }
        return availableName;
    }
}
