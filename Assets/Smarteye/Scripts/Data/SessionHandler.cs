using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

public class SessionHandler : MonoBehaviour
{
    public SettingData currentSettingData;

    public bool RememberMe {
        get { return currentSettingData.rememberMe; }
        set { currentSettingData.rememberMe = value; }
    }

    public string UserLastLogin {
        get { return currentSettingData.userLastLogin; }
        set { currentSettingData.userLastLogin = value; }
    }

    public UserData CurrentUserData {
        get { return currentSettingData.currentUserData; }
        set { currentSettingData.currentUserData = value; }
    }

    public static SessionHandler Instance { get; private set; }

    private void Awake() {
        if (Instance == null) {
            Instance = this;
        } else {
            Destroy(this);
        }
    }

    public void ReadSettingData() {
        string path = StaticUrl.GetSettingDataPath();
        if (!File.Exists(path)) {
            currentSettingData = new SettingData();
            WriteSettingData();
        }
        StreamReader reader = new StreamReader(path);
        string sData = reader.ReadToEnd();
        JsonUtility.FromJsonOverwrite(sData, currentSettingData);
        reader.Close();
    }

    public void WriteSettingData() {
        string path = StaticUrl.GetSettingDataPath();
        string sData = JsonUtility.ToJson(currentSettingData, true);
        byte[] results = Encoding.ASCII.GetBytes(sData);
        File.WriteAllBytes(path, results);
    }

    public void Logout() {
        currentSettingData.currentUserData = null;
        WriteSettingData();
    }
}
