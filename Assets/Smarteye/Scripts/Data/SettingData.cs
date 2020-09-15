using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "setting_data", menuName = "Setting data")]
public class SettingData : ScriptableObject
{
    public bool rememberMe;
    public string userLastLogin;
    public UserData currentUserData;
    public List<RecentProject> recentProjectList = new List<RecentProject>();
}

[Serializable]
public class RecentProject {
    public string projectName;
    public string projectPath;

    public RecentProject (string _name, string _path) {
        projectName = _name;
        projectPath = _path;
        projectPath = projectPath.Replace("/","\\");
    }
}
