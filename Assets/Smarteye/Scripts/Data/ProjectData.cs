using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "project_data", menuName = "Project data")]
public class ProjectData : ScriptableObject {
    public string projectId;
    public string projectTitle;
    public string category;
    public string privacy;
    public string description;
    public string thumbnail;

    public void SetNew(string _title) {
        projectId = "";
        projectTitle = _title;
        category = "";
        privacy = "";
        description = "";
        thumbnail = "";
    }
}
