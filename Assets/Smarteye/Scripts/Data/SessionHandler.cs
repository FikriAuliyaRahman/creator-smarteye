using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

public class SessionHandler : MonoBehaviour
{
    [SerializeField]
    private SettingData currentSettingData;
    [SerializeField]
    private ProjectData currentProjectData;
    [SerializeField]
    private VrData currentVrData;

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

    public List<RecentProject> RecentProjectList {
        get { return currentSettingData.recentProjectList; }
        set { currentSettingData.recentProjectList = value; }
    }

    public string ProjectDataName {
        get { return currentProjectData.projectTitle; }
        set { currentProjectData.projectTitle = value; }
    }

    public List<VrData.RoomComponent> VrDataRoomList {
        get { return currentVrData.roomList; }
        set { currentVrData.roomList = value; }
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

    public void ReadProjectData() {
        string path = StaticUrl.projectDataPath;
        StreamReader reader = new StreamReader(path);
        string sData = reader.ReadToEnd();
        JsonUtility.FromJsonOverwrite(sData, currentProjectData);
        reader.Close();
    }

    public void WriteProjectData() {
        string path = StaticUrl.projectDataPath;
        string sData = JsonUtility.ToJson(currentProjectData, true);
        byte[] results = Encoding.ASCII.GetBytes(sData);
        File.WriteAllBytes(path, results);
    }

    public void ReadVrData() {
        string path = StaticUrl.vrDataPath;
        StreamReader reader = new StreamReader(path);
        string sData = reader.ReadToEnd();
        JsonUtility.FromJsonOverwrite(sData, currentVrData);
        reader.Close();
        VrDataHandler.Instance.SetScenarioNameList();
    }

    public void WriteVrData() {
        string path = StaticUrl.vrDataPath;
        string sData = JsonUtility.ToJson(currentVrData, true);
        byte[] results = Encoding.ASCII.GetBytes(sData);
        File.WriteAllBytes(path, results);
    }

    public void CreateNewProjectData(string projectName) {
        currentVrData.SetNew(projectName);
        currentProjectData.SetNew(projectName);
        WriteVrData();
        WriteProjectData();
    }

    public void ClearProjectData() {
        currentProjectData.SetNew("");
    }

    public void Logout() {
        currentSettingData.currentUserData = null;
        WriteSettingData();
    }
}
