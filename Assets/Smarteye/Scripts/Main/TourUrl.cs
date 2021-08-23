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
        ToastMessageHandler.Instance.ActiveToastMessageWithTime("Url copied to clipboard", 2f);
        GUIUtility.systemCopyBuffer = url;
    }

    public void ResetText() {
        UrlText.text = "";
    }
}
