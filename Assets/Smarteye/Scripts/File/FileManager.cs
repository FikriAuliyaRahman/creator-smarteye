using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum FileType {
    image,
    video,
    image_video,
    audio
}

namespace Crosstales.FB.Demo {
    public class FileManager : MonoBehaviour {
        public static FileManager Instance { get; private set; }

        private void Awake() {
            if (Instance == null) {
                Instance = this;
            } else {
                Destroy(this);
            }
        }

        public event Action<string> FilePath = delegate { };
        public event Action<string[]> FilesPath = delegate { };

        public void OpenFile(FileType fileType, Action<string> output) {
            string path = FileBrowser.OpenSingleFile("Open Files", string.Empty, TypeToString(fileType));
            if (path.Length == 0)
                return;
            FilePath = output;
            FilePath(path);
        }

        public void OpenFile(FileType fileType, Action<string> output, string folderPath) {
            string path = FileBrowser.OpenSingleFile("Open Files", folderPath, TypeToString(fileType));
            if (path.Length == 0)
                return;
            FilePath = output;
            FilePath(path);
        }

        public void OpenFiles(FileType fileType, Action<string[]> output) {
            string[] paths = FileBrowser.OpenFiles("Open Files", string.Empty, TypeToString(fileType));
            if (paths.Length == 0)
                return;
            FilesPath = output;
            FilesPath(paths);
        }

        public void SaveFile(FileType fileType, Action<string> output) {
            string path = FileBrowser.SaveFile("Save File", string.Empty, "MySaveFile", TypeToString(fileType));
            if (path.Length == 0)
                return;
            FilePath = output;
            FilePath(path);
        }

        public void OpenFolder(Action<string> output, string folderPath) {
            string path = FileBrowser.OpenSingleFolder("Open Folder", folderPath);
            if (path.Length == 0)
                return;
            FilePath = output;
            FilePath(path);
        }

        private ExtensionFilter[] TypeToString(FileType fileType) {
            ExtensionFilter[] extensions = new ExtensionFilter[1];
            switch (fileType) {
                case FileType.image:
                extensions = new[] { new ExtensionFilter("Image Files", "png", "jpg", "jpeg") };
                break;
                case FileType.video:
                extensions = new[] { new ExtensionFilter("Video Files", "mp4") };
                break;
                case FileType.image_video:
                extensions = new[] { new ExtensionFilter("Image & Video Files", "png", "jpg", "jpeg", "mp4") };
                break;
                case FileType.audio:
                extensions = new[] { new ExtensionFilter("Audio Files", "mp3") };
                break;
                default:
                break;
            }
            return extensions;
        }
    }
}
