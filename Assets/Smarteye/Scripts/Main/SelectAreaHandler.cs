using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SelectAreaHandler : MonoBehaviour
{
    [SerializeField]
    private GameObject panel;
    [SerializeField]
    private ObjectPool sceneRoomPool;
    [SerializeField]
    private Text sceneIndexText;
    [SerializeField]
    private Transform sceneListContent;

    public void OnPreviewEvent() {
        panel.SetActive(false);
        SpawnAllSpawnSceneThumbnail();
    }

    public void TogglePanel() {
        panel.SetActive(!panel.activeSelf);
    }

    public void BackToHome() {
        if (sceneListContent.childCount == 0)
            return;
        SceneThumbnail thumbnail = sceneListContent.GetChild(0).GetComponentInChildren<SceneThumbnail>();
        thumbnail.SelectScenario();
    }

    public void OnSelectedThumbnail() {
        List<VrData.RoomComponent> sceneList = SessionHandler.Instance.VrDataRoomList;
        sceneIndexText.text = $"Scene {sceneList.IndexOf(StaticData.currentSceneThumbnail.GetVrRoom()) + 1}/{sceneList.Count}";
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
}
