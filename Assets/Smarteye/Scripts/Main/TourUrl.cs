using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TourUrl : MonoBehaviour
{
    [SerializeField]
    private Text UrlText;
    private string url;

    public void UpdateText() {
        url = SessionHandler.Instance.ProjectId;
        if (!string.IsNullOrEmpty(url)) {
            url = "https://tour.smarteye.id/?id=" + url;
        }
        UrlText.text = url;
    }

    public void CopyUrl() {
        GUIUtility.systemCopyBuffer = url;
    }
}
