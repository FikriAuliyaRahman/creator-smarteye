using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TourUrl : MonoBehaviour
{
    [SerializeField]
    private Text urlText;

    [SerializeField]
    private List<GameObject> tourComponentList;

    private string url;

    public void UpdateText()
    {
        url = SessionHandler.Instance.ProjectId;
        if (!string.IsNullOrEmpty(url))
        {
            url = "https://tour-unjani-dev.metanesia.id/";
        }
        urlText.text = url;
        SetTourUrlVisible();
    }

    public void SetTourUrlVisible()
    {
        if (urlText.text.Length == 0)
        {
            for (int i = 0; i < tourComponentList.Count; i++)
            {
                tourComponentList[i].SetActive(false);
            }
        }
        else
        {
            for (int i = 0; i < tourComponentList.Count; i++)
            {
                tourComponentList[i].SetActive(true);
            }
        }
    }

    public void CopyUrl()
    {
        ToastMessageHandler.Instance.ActiveToastMessageWithTime("Url copied to clipboard", 2f);
        GUIUtility.systemCopyBuffer = url;
    }

    public void ResetText()
    {
        urlText.text = "";
        SetTourUrlVisible();
    }
}