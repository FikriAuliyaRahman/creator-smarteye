using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PivotDegree : MonoBehaviour
{
    [SerializeField]
    private Text text;
    [SerializeField]
    private List<GameObject> verticalImage;
    [SerializeField]
    private List<GameObject> horizontalImage;

    public void InitPivot(bool isHorizontal, float degree) {
        if (isHorizontal) {
            this.transform.localRotation = Quaternion.Euler(new Vector3(0, degree, 0));
        } else {
            this.transform.localRotation = Quaternion.Euler(new Vector3(degree, 0, 0));
        }
        for (int i = 0; i < verticalImage.Count; i++) {
            verticalImage[i].SetActive(!isHorizontal);
        }
        for (int i = 0; i < horizontalImage.Count; i++) {
            horizontalImage[i].SetActive(isHorizontal);
        }
        text.text = degree.ToString("f0");
    }
}
