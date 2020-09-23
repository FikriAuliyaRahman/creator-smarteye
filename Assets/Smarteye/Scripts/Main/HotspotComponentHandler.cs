using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HotspotComponentHandler : MonoBehaviour
{
    [SerializeField]
    private RectTransform hotspotComponentContent;
    [SerializeField]
    private ObjectPool hotspotPool;

    public static HotspotComponentHandler Instance { get; private set; }

    private void Awake() {
        if (Instance == null) {
            Instance = this;
        } else {
            Destroy(this);
        }
    }

    public void RefreshContentRect() {
        LayoutRebuilder.ForceRebuildLayoutImmediate(hotspotComponentContent);
    }

    public void SpawnAllHotspotObj() {
        ResetAllAudioListObj();
    }

    public void AddNewHotspot() {
        SpawnHotspotObj();
    }

    private void SpawnHotspotObj() {
        GameObject g = hotspotPool.GetObjectFromPool();
        Transform gT = g.transform;
        gT.SetParent(hotspotComponentContent);
        gT.localScale = Vector3.one;
        gT.SetAsLastSibling();
        gT.GetComponent<HotspotObj>().InitObj();
    }

    private void ResetAllAudioListObj() {
        HotspotObj[] objs = hotspotComponentContent.GetComponentsInChildren<HotspotObj>();
        for (int i = 0; i < objs.Length; i++) {
            hotspotPool.AddObjectToPool(objs[i].gameObject);
        }
    }
}
