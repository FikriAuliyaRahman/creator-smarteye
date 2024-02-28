using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class ServerUrlHandler : MonoBehaviour {
    public enum UrlType {
        dev,
        staging,
        prod
    }

    [Serializable]
    public class ServerUrlType {
        public ServerUrlData production;
        public ServerUrlData staging;
        public ServerUrlData development;
    }

    [Serializable]
    public class ServerUrlData {
        public string baseUrl;
    }

    public UrlType urlType;
    public ServerUrlType serverUrlType;

    public static ServerUrlHandler Instance { get; private set; }

    private void Awake() {
        if (Instance == null) {
            Instance = this;
        } else {
            Destroy(this);
        }
    }

    public IEnumerator SetServerUrl() {
        string serverUrl = "";
        string url = "https://assets-public-prod.metanesia.id/platform-smarteye-assets-production/android-vr-app.json";
        using (UnityWebRequest webRequest = UnityWebRequest.Get(url)) {
            yield return webRequest.SendWebRequest();
            if (webRequest.isNetworkError || webRequest.isHttpError) {
                Debug.Log(webRequest.error);
            } else {
                string result = webRequest.downloadHandler.text;
                serverUrlType = JsonUtility.FromJson<ServerUrlType>(result);
            }
        }
        switch (urlType) {
            case UrlType.dev:
            serverUrl = serverUrlType.development.baseUrl;
            break;
            case UrlType.staging:
            serverUrl = serverUrlType.staging.baseUrl;
            break;
            case UrlType.prod:
            serverUrl = serverUrlType.production.baseUrl;
            break;
            default:
            break;
        }
        StaticUrl.serverUrl = serverUrl;
    }

    public string GetServerType() {
        return urlType.ToString();
    }
}