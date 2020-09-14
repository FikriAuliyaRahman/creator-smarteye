using Crosstales.FB.Demo;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ProjectHandler : MonoBehaviour
{
    public GameObject newProject;
    public InputField inputNewProjectTitle;
    public InputField inputNewProjectLocation;

    public static ProjectHandler Instance { get; private set; }

    private void Awake() {
        if (Instance == null) {
            Instance = this;
        } else {
            Destroy(this);
        }
    }

    #region Open Project
    public void OpenExistingProject() {
        string defaultProjectDirectoryPath = StaticUrl.GetDefaultProjectDirectoryPath();
        FileManager.Instance.OpenFolder(OpenExistingProjectDone, defaultProjectDirectoryPath);
    }

    public void OpenExistingProjectDone(string path) {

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
}
