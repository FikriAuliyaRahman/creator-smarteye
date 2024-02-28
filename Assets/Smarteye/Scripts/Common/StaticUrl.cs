using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

public static class StaticUrl {
    public static string vrData = "vrdata.json";
    public static string quizData = "vrquizdata.json";
    public static string settingData = "settingdata.json";
    public static string projectData = "projectdata.json";
    public static string projectsDownloadedData = "projects_downloaded.json";

    public static string imageFolder = "images";
    public static string imageFolderPath;
    public static string imageSlideFolder = "popups";
    public static string imageSlideFolderPath;
    public static string imageTutorialFolder = "tutorials";
    public static string imageTutorialFolderPath;
    public static string imageMapFolder = "maps";
    public static string imageMapFolderPath;
    public static string audioFolder = "audios";
    public static string audioFolderPath;


    public static string projectPath;
    public static string vrDataPath;
    public static string projectDataPath;
    
    
    
    public static string localUrl = Application.persistentDataPath;
    public static string serverUrl;

    public static void InitProjectPath(string path) {
        projectPath = path;
        vrDataPath = Path.Combine(projectPath, vrData);
        projectDataPath = Path.Combine(projectPath, projectData);
        imageFolderPath = Path.Combine(projectPath, imageFolder);
        imageSlideFolderPath = Path.Combine(projectPath, imageSlideFolder);
        imageTutorialFolderPath = Path.Combine(projectPath, imageTutorialFolder);
        imageMapFolderPath = Path.Combine(projectPath, imageMapFolder);
        audioFolderPath = Path.Combine(projectPath, audioFolder);
        Directory.CreateDirectory(imageFolderPath);
        Directory.CreateDirectory(imageSlideFolderPath);
        Directory.CreateDirectory(imageTutorialFolderPath);
        Directory.CreateDirectory(imageMapFolderPath);
        Directory.CreateDirectory(audioFolderPath);
    }

    public static string GetSettingDataPath() {
        string path = System.IO.Path.Combine(localUrl, settingData);
        return path;
    }

    public static string GetDefaultProjectDirectoryPath() {
        string path = System.IO.Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.MyDocuments), 
            "Smarteye VR Creator");
        CreateLocalDir(path);
        return path;
    }

    public static string LocalDirData(string dirName) {
        string path = System.IO.Path.Combine(localUrl, dirName);
        return path;
    }

    public static string ServerDirData(string dirName) {
        string path = System.IO.Path.Combine(serverUrl, dirName);
        return path;
    }

    public static string LocalFileName(string dirName, string fileName) {
        string path = System.IO.Path.Combine(LocalDirData(dirName), fileName);
        return path;
    }

    public static string ServerFileName(string dirName, string fileName) {
        string path = System.IO.Path.Combine(ServerDirData(dirName), fileName);
        return path;
    }

    public static bool LocalFileExist(string dirName, string fileName) {
        bool exist = File.Exists(System.IO.Path.Combine(LocalDirData(dirName), fileName));
        return exist;
    }

    public static void CreateLocalDir(string dirName) {
        if (!Directory.Exists(LocalDirData(dirName))) {
            Directory.CreateDirectory(LocalDirData(dirName));
        }
    }
}
