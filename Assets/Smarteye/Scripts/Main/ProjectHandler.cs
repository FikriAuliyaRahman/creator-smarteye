using Crosstales.FB.Demo;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

public class ProjectHandler : MonoBehaviour
{
    [SerializeField]
    private GameEvent OnResetProject;
    [SerializeField]
    private AddSceneThumbnail addSceneThumbnail;
    [SerializeField]
    private GameObject newProject;
    [SerializeField]
    private InputField inputNewProjectTitle;
    [SerializeField]
    private InputField inputNewProjectLocation;
    [SerializeField]
    private ObjectPool projectRecentPool;
    [SerializeField]
    private RectTransform projectRecentListRect;
    [SerializeField]
    private RectTransform projectRecentObjRect;

    public static ProjectHandler Instance { get; private set; }

    private void Awake() {
        if (Instance == null) {
            Instance = this;
        } else {
            Destroy(this);
        }
    }

    public void InitHandler() {
        CloseNewProject();
        InitRecentProject();
    }

    #region Open Project
    public void OpenExistingProject() {
        string defaultProjectDirectoryPath = StaticUrl.GetDefaultProjectDirectoryPath();
        FileManager.Instance.OpenFolder(OpenExistingProjectDone, defaultProjectDirectoryPath);
    }

    public void OpenExistingProjectDone(string path) {
        if (!ProjectValid(path)) {
            MessageHandler.Instance.ActivePanel("Project is invalid");
            return;
        }
        StaticUrl.InitProjectPath(path);
        LoadProject();
    }
    #endregion
    #region New Project
    public void CloseNewProject() {
        newProject.SetActive(false);
        ToastMessageHandler.Instance.DeactiveToastMessage();
        BackHandler.Instance.AssignBackEvent(null);
    }

    public void OpenNewProject() {
        newProject.SetActive(true);
        inputNewProjectTitle.text = "";
        inputNewProjectLocation.text = StaticUrl.GetDefaultProjectDirectoryPath();
        BackHandler.Instance.AssignBackEvent(CloseNewProject);
    }

    public void ChangeProjectLocation() {
        FileManager.Instance.OpenFolder(ChangeProjectLocationDone, inputNewProjectLocation.text);
    }

    public void ChangeProjectLocationDone(string path) {
        inputNewProjectLocation.text = path;
    }

    public void OnValueChangeProjectTitle() {
        CheckDigitLetterSpaceCharacter(inputNewProjectLocation);
    }

    public void CreateProject() {
        if (string.IsNullOrEmpty(inputNewProjectTitle.text) || 
            string.IsNullOrWhiteSpace(inputNewProjectTitle.text)) {
            ToastMessageHandler.Instance.ActiveToastMessage("Project title cannot be empty", false);
            return;
        }
        if(inputNewProjectLocation.text.Length == 1) {
            inputNewProjectLocation.text += ":";
        }
        string projectPath = inputNewProjectLocation.text + "/" + inputNewProjectTitle.text;

        if (inputNewProjectTitle.text.Any(ch => !char.IsLetterOrDigit(ch))) {
            ToastMessageHandler.Instance.ActiveToastMessage("Project name cannot contain special character", false);
            return;
        }

        if (Directory.Exists(projectPath)) {
            ToastMessageHandler.Instance.ActiveToastMessage("Project already exist", false);
            return;
        }

        StaticUrl.InitProjectPath(projectPath);
        Directory.CreateDirectory(StaticUrl.projectPath);
        Directory.CreateDirectory(StaticUrl.imageFolderPath);
        Directory.CreateDirectory(StaticUrl.audioFolderPath);
        Directory.CreateDirectory(StaticUrl.imageTutorialFolderPath);

        SessionHandler.Instance.CreateNewProjectData(inputNewProjectTitle.text);

        LoadProject();
        CloseNewProject();
    }
    #endregion

    #region Recent Project
    public void InitRecentProject() {
        ResetAllProjectRecentObj();
        int listAmount = Mathf.FloorToInt(projectRecentListRect.rect.height / projectRecentObjRect.rect.height);
        List<RecentProject> recentProjectList = SessionHandler.Instance.RecentProjectList;

        List<RecentProject> recentProjectToRemove = new List<RecentProject>();
        for (int i = 0; i < recentProjectList.Count; i++) {
            if (Directory.Exists(recentProjectList[i].projectPath)) {
                if (!ProjectValid(recentProjectList[i].projectPath)) {
                    recentProjectToRemove.Add(recentProjectList[i]);
                }
            } else {
                recentProjectToRemove.Add(recentProjectList[i]);
            }
        }
        for (int i = 0; i < recentProjectToRemove.Count; i++) {
            recentProjectList.Remove(recentProjectToRemove[i]);
        }

        if(recentProjectList.Count < listAmount) {
            listAmount = recentProjectList.Count;
        }
        for (int i = 0; i < listAmount; i++) {
            SpawnProjectRecent(recentProjectList[i]);
        }

        SessionHandler.Instance.WriteSettingData();
    }


    private void SpawnProjectRecent(RecentProject recentProject) {
        GameObject g = projectRecentPool.GetObjectFromPool();
        Transform gTransform = g.transform;
        gTransform.SetParent(projectRecentListRect);
        gTransform.localScale = Vector3.one;
        gTransform.localPosition = Vector3.zero;
        gTransform.SetAsLastSibling();
        gTransform.GetComponent<ProjectRecentObj>().InitObj(recentProject);
    }

    private void ResetAllProjectRecentObj() {
        ProjectRecentObj[] list = projectRecentListRect.GetComponentsInChildren<ProjectRecentObj>();
        for (int i = 0; i < list.Length; i++) {
            projectRecentPool.AddObjectToPool(list[i].gameObject);
        }
    }
    #endregion

    private void CheckDigitLetterSpaceCharacter(InputField inputField) {
        if (inputField.text.Length > 0) {
            char c = inputField.text[inputField.text.Length - 1];
            if (char.IsDigit(c) || char.IsLetter(c) || char.IsWhiteSpace(c)) {
                return;
            } else {
                CullLastChar(inputField);
            }
        }
    }

    private void CullLastChar(InputField inputField) {
        inputField.text = inputField.text.Substring(0, inputField.text.Length - 1);
    }

    private void UpdateRecentProjectList(RecentProject newRecent) {
        List<RecentProject> recentProjectList = SessionHandler.Instance.RecentProjectList;
        bool itemExist = recentProjectList.Exists(result => result.projectPath == newRecent.projectPath);
        while (itemExist) {
            int itemIndex = recentProjectList.FindIndex(result => result.projectPath == newRecent.projectPath);
            recentProjectList.RemoveAt(itemIndex);
            itemExist = recentProjectList.Exists(result => result.projectPath == newRecent.projectPath);
        }
        recentProjectList.Insert(0, newRecent);
        if (recentProjectList.Count > 10) {
            recentProjectList.RemoveAt(recentProjectList.Count - 1);
        }
        SessionHandler.Instance.WriteSettingData();
    }

    private bool ProjectValid(string path) {
        string[] files = Directory.GetFiles(path).Select(Path.GetFileName).ToArray();
        bool vrDataExist = false;
        bool projectDataExist = false;
        for (int i = 0; i < files.Length; i++) {
            if (files[i] == StaticUrl.projectData) {
                projectDataExist = true;
            } else if (files[i] == StaticUrl.vrData) {
                vrDataExist = true;
            }
        }
        return (projectDataExist && vrDataExist);
    }

    private void LoadProject() {
        OnResetProject.Raise();
        SessionHandler.Instance.ReadProjectData();
        SessionHandler.Instance.ReadVrData();
        RecentProject recentProject = new RecentProject(SessionHandler.Instance.ProjectDataName, StaticUrl.projectPath);
        UpdateRecentProjectList(recentProject);
        StartCoroutine(LoadProjectCo());
    }

    private IEnumerator LoadProjectCo() {
        ProcessNotifHandler.Instance.ActivePanel("Initializing project...");
        yield return StartCoroutine(AudioLibraryHandler.Instance.InitHandler());
        yield return StartCoroutine(SceneListHandler.Instance.InitHandler());
        SphereEditModeHandler.Instance.InitHandler();
        MainHandler.Instance.OpenContentEdit();
        ProcessNotifHandler.Instance.Done();
    }
}
