using Crosstales.FB.Demo;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class SceneListHandler : MonoBehaviour
{
    [SerializeField]
    private ObjectPool sceneRoomPool;
    [SerializeField]
    private Transform sceneListContent;
    [SerializeField]
    private List<VrData.RoomComponent> sceneList = new List<VrData.RoomComponent>();
    [SerializeField]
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

    public void AddScene() {
        FileManager.Instance.OpenFile(FileType.image_video, AddSceneDone);
    }

    public void AddSceneDone(string url) {
        ConfirmationHandler.Instance.ActivePanel("Is the following file is a 360 media : " + Path.GetFileName(url) + "?", SetNewScene);
        pathImageCache = url;
    }

    private void SetNewScene() {
        VrDataHandler.Instance.CopyImageFile(pathImageCache);
        VrData.RoomComponent newSceneRoom = new VrData.RoomComponent();
        newSceneRoom.roomName = "New Room";
        newSceneRoom.roomTexture = Path.GetFileName(VrDataHandler.Instance.GetLastSaveImagePath());
        sceneList.Add(newSceneRoom);
        StartCoroutine(SpawnNewSceneThumbnailCoroutine(VrDataHandler.Instance.GetLastSaveImagePath()));
    }

    private IEnumerator SpawnNewSceneThumbnailCoroutine(string path) {
        yield return StartCoroutine(VrDataHandler.Instance.SetTextureCachedByPath(path));
        SpawnScenarioRoomListObj(sceneList.Count - 1, true);
    }

    private void SpawnScenarioRoomListObj(int i, bool isSelect = false) {
        GameObject g = sceneRoomPool.GetObjectFromPool();
        Transform gTransform = g.transform;
        gTransform.SetParent(sceneListContent);
        gTransform.localScale = Vector3.one;
        gTransform.localPosition = Vector3.zero;
        gTransform.SetAsLastSibling();
        SceneThumbnail sceneThumbnail = gTransform.GetComponent<SceneThumbnail>();
        sceneThumbnail.InitScenarioRoomObj(sceneList[i]);
        if (isSelect) {
            sceneThumbnail.SelectScenario();
        }
    }
}
