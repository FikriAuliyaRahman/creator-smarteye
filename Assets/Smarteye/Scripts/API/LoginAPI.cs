using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class LoginAPI : MonoBehaviour
{
    public void Login(WWWForm formData, Action<string, bool> eventDone) {
        WWWForm form = formData;
        StartCoroutine(LoginCoroutine(form, eventDone));
    }

    private IEnumerator LoginCoroutine(WWWForm form, Action<string, bool> eventDone = null) {
        ProcessNotifHandler.Instance.ActivePanel("Login");
        bool isSuccess = false;
        string url = StaticUrl.serverUrl + "/api/v1/auth/login";
        using (UnityWebRequest webRequest = UnityWebRequest.Post(url, form)) {
            print(url);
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
