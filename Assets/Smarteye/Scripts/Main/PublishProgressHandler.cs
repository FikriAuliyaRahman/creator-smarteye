using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PublishProgressHandler : MonoBehaviour
{
    [SerializeField]
    private Text textProgress;

    private void Update() {
        textProgress.text = (StaticData.uploadProgress * 100).ToString("f0") + " %";
    }
}
