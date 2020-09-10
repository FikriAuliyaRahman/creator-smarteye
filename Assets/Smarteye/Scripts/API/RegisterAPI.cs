using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class RegisterAPI : MonoBehaviour
{
    public void Register(WWWForm formData, Action<string, bool> eventDone) {
        WWWForm form = formData;
        StartCoroutine(RegisterCoroutine(form, eventDone));
    }

    private IEnumerator RegisterCoroutine(WWWForm form, Action<string, bool> eventDone = null) {
        ProcessNotifHandler.Instance.ActivePanel("Register");
        bool isSuccess = false;
        string url = StaticUrl.serverUrl + "/api/v1/auth/register";
        using (UnityWebRequest webRequest = UnityWebRequest.Post(url, form)) {
            yield return webRequest.SendWebRequest();
            string result = webRequest.downloadHandler.text;
            if (webRequest.isNetworkError || webRequest.isHttpError) {
                isSuccess = false;
                Debug.Log(webRequest.downloadHandler.text);
                Debug.Log(webRequest.error);
            } else {
                isSuccess = true;
            }
            eventDone?.Invoke(result, isSuccess);
        }
        ProcessNotifHandler.Instance.Done();
    }
}
