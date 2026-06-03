using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

public class SessionHandler : MonoBehaviour
{
    [SerializeField]
    private GameEvent OnReadProjectData;

    [SerializeField]
    private GameEvent OnWriteProjectData;

    [SerializeField]
    private SettingData currentSettingData;

    [SerializeField]
    private ProjectData currentProjectData;

    [SerializeField]
    private VrData currentVrData;

    private List<string> imageSlideUrlList = new List<string>();

    public ProjectData ProjectData
    {
        get { return currentProjectData; }
        set { currentProjectData = value; }
    }

    public VrData VrData
    {
        get { return currentVrData; }
        set { currentVrData = value; }
    }

    public bool RememberMe
    {
        get { return currentSettingData.rememberMe; }
        set { currentSettingData.rememberMe = value; }
    }

    public string UserLastLogin
    {
        get { return currentSettingData.userLastLogin; }
        set { currentSettingData.userLastLogin = value; }
    }

    public UserData CurrentUserData
    {
        get { return currentSettingData.currentUserData; }
        set { currentSettingData.currentUserData = value; }
    }

    public List<RecentProject> RecentProjectList
    {
        get { return currentSettingData.recentProjectList; }
        set { currentSettingData.recentProjectList = value; }
    }

    public string ProjectDataName
    {
        get { return currentProjectData.projectTitle; }
        set { currentProjectData.projectTitle = value; }
    }

    public string ProjectDescription
    {
        get { return currentProjectData.description; }
        set { currentProjectData.description = value; }
    }

    public string ProjectCategory
    {
        get { return currentProjectData.category; }
        set { currentProjectData.category = value; }
    }

    public string ProjectThumbnail
    {
        get { return currentProjectData.thumbnail; }
        set { currentProjectData.thumbnail = value; }
    }

    public string ProjectPrivacy
    {
        get { return currentProjectData.privacy; }
        set { currentProjectData.privacy = value; }
    }

    public string ProjectId
    {
        get { return currentProjectData.projectId; }
        set { currentProjectData.projectId = value; }
    }

    public List<VrData.RoomComponent> VrDataRoomList
    {
        get { return currentVrData.roomList; }
        set { currentVrData.roomList = value; }
    }

    public static SessionHandler Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(this);
        }
    }

    public void ClearAllData()
    {
        currentProjectData.SetNew("");
        currentVrData.SetNew("");
    }

    public void ClearSettingData()
    {
        string path = StaticUrl.GetSettingDataPath();
        if (File.Exists(path))
        {
            File.Delete(path);
        }
        ClearAllData();
        SceneLoader.Instance.LoadScene("Start");
    }

    public void ReadSettingData()
    {
        string path = StaticUrl.GetSettingDataPath();
        if (!File.Exists(path))
        {
            currentSettingData = new SettingData();
            WriteSettingData();
        }
        StreamReader reader = new StreamReader(path);
        string sData = reader.ReadToEnd();
        JsonUtility.FromJsonOverwrite(sData, currentSettingData);
        reader.Close();
    }

    public void WriteSettingData()
    {
        string path = StaticUrl.GetSettingDataPath();
        string sData = JsonUtility.ToJson(currentSettingData, true);
        byte[] results = Encoding.ASCII.GetBytes(sData);
        File.WriteAllBytes(path, results);
    }

    public void ReadProjectData()
    {
        string path = StaticUrl.projectDataPath;
        StreamReader reader = new StreamReader(path);
        string sData = reader.ReadToEnd();
        JsonUtility.FromJsonOverwrite(sData, currentProjectData);
        reader.Close();
        OnReadProjectData.Raise();
    }

    public void WriteProjectData()
    {
        if (string.IsNullOrEmpty(StaticUrl.projectDataPath))
            return;
        string path = StaticUrl.projectDataPath;
        string sData = JsonUtility.ToJson(currentProjectData, true);
        byte[] results = Encoding.ASCII.GetBytes(sData);
        File.WriteAllBytes(path, results);
        OnWriteProjectData.Raise();
    }

    public void ReadVrData()
    {
        string path = StaticUrl.vrDataPath;
        StreamReader reader = new StreamReader(path);
        string sData = reader.ReadToEnd();
        Debug.Log(currentVrData + sData);
        JsonUtility.FromJsonOverwrite(sData, currentVrData);
        reader.Close();
        VrDataHandler.Instance.SetScenarioNameList();
    }

    public void WriteVrData()
    {
        string path = StaticUrl.vrDataPath;
        string sData = JsonUtility.ToJson(currentVrData, true);
        byte[] results = Encoding.ASCII.GetBytes(sData);
        File.WriteAllBytes(path, results);
    }

    public void SetImageSlideData()
    {
        imageSlideUrlList.Clear();
        for (int i = 0; i < currentVrData.roomList.Count; i++)
        {
            GetImageSlideRoom(currentVrData.roomList[i]);
        }
        //Delete Unused Images
        string[] imageSlideFilePaths = Directory.GetFiles(StaticUrl.imageSlideFolderPath);
        for (int i = 0; i < imageSlideFilePaths.Length; i++)
        {
            string fileName = Path.GetFileName(imageSlideFilePaths[i]);
            string filePath = Path.Combine(StaticUrl.imageSlideFolderPath, fileName);
            string templatePath = "/" + StaticUrl.imageSlideFolder + "/" + fileName;
            if (!imageSlideUrlList.Contains(templatePath))
            {
                File.Delete(filePath);
            }
        }
    }

    private void GetImageSlideRoom(VrData.RoomComponent room)
    {
        for (int i = 0; i < room.imageSlidePopup.Count; i++)
        {
            GetImageSlideContent(room.imageSlidePopup[i].content);
        }
    }

    private void GetImageSlideContent(VrData.ImageContent content)
    {
        for (int i = 0; i < content.slides.Count; i++)
        {
            string originUrl = content.slides[i].imgUrl;
            string fileName = Path.GetFileName(originUrl);
            string fileNameRemoveSpace = fileName.Replace(" ", "");
            string templatePath = "/" + StaticUrl.imageSlideFolder + "/" + fileNameRemoveSpace;
            string copyUrl = Path.Combine(StaticUrl.imageSlideFolderPath, fileNameRemoveSpace);
            content.slides[i].imgUrl = templatePath;
            if (originUrl != templatePath)
            {
                File.Copy(originUrl, copyUrl, true);
            }
            imageSlideUrlList.Add(content.slides[i].imgUrl);
        }
    }

    public void CreateNewProjectData(string projectName)
    {
        currentVrData.SetNew(projectName);
        currentProjectData.SetNew(projectName);
        WriteVrData();
        WriteProjectData();
    }

    public void ClearProjectData()
    {
        currentProjectData.SetNew("");
    }

    public void EditProjectDataName(string name)
    {
        currentProjectData.projectTitle = name;
    }

    public void EditProjectDescription(string name)
    {
        currentProjectData.description = name;
    }

    public void EditProjectCategory(string name)
    {
        currentProjectData.category = name;
    }

    public void EditProjectThumbnail(string name)
    {
        currentProjectData.thumbnail = name;
    }

    public void EditProjectPrivacy(string name)
    {
        currentProjectData.privacy = name;
    }

    public void Logout()
    {
        currentSettingData.currentUserData = null;
        WriteSettingData();
    }

    //private string GetAvailableImagePath(string url) {
    //    int imageFileIndex = 1;
    //    string savePath = url;
    //    if (!File.Exists(url)) {
    //        return savePath;
    //    }
    //    string ext = Path.GetExtension(url);
    //    string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(url);
    //    string folderPath = Path.GetDirectoryName(url);
    //    savePath = Path.Combine(folderPath, fileNameWithoutExtension + "-" + imageFileIndex.ToString() + ext);
    //    while (File.Exists(savePath)) {
    //        imageFileIndex++;
    //        savePath = Path.Combine(StaticUrl.imageFolderPath, imageFileIndex.ToString() + ext);
    //    }
    //    return savePath;
    //}
}