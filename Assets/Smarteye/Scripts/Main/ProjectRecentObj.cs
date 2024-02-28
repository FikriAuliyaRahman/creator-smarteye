using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ProjectRecentObj : MonoBehaviour
{
    [SerializeField]
    private Text text_Name;
    [SerializeField]
    private Text text_Path;
    private RecentProject recentProject;

    public void InitObj(RecentProject _recentProject) {
        recentProject = _recentProject;
        text_Name.text = recentProject.projectName;
        text_Path.text = recentProject.projectPath;
    }

    public void Open() {
        ProjectHandler.Instance.OpenExistingProjectDone(recentProject.projectPath);
    }
}
