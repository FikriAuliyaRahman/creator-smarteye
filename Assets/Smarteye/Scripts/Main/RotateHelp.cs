using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotateHelp : MonoBehaviour
{
    [SerializeField]
    private List<GameObject> objList = new List<GameObject>();

    private void Start() {
        DisableAllObj();
    }

    private void DisableAllObj() {
        for (int i = 0; i < objList.Count; i++) {
            objList[i].SetActive(false);
        }
    }

    public void SetActive() {
        DisableAllObj();
        this.transform.position = StaticData.currentButtonTransform.position;
        objList[StaticData.helpIndexCode].SetActive(true);
    }

    public void SetDisable() {
        DisableAllObj();
    }
}
