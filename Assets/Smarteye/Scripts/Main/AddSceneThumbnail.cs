using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AddSceneThumbnail : MonoBehaviour
{
    [SerializeField]
    private Image stroke;
    [SerializeField]
    private Image button_Image;
    [SerializeField]
    private ButtonWithFx button;
    [SerializeField]
    private GameObject buttonInfo;
    [SerializeField]
    private GameEvent OnButtonInfoEnter;
    [SerializeField]
    private GameEvent OnButtonInfoExit;
    [SerializeField]
    private Image picture;
    [SerializeField]
    private Color disableColor;
    [SerializeField]
    private Color enableColor;

    public void RefreshStatus() {
        bool isEnable = !string.IsNullOrEmpty(SessionHandler.Instance.ProjectDataName);
        if (isEnable) {
            EnableButton();
        } else {
            DisableButton();
        }
    }

    public void ActiveInfo(bool isActive) {
        if (isActive) {
            StaticData.helpIndexCode = 2;
            StaticData.currentButtonTransform = buttonInfo.transform;
            OnButtonInfoEnter.Raise();
        } else {
            OnButtonInfoExit.Raise();
        }
    }

    public void EnableButton() {
        button.enabled = true;
        buttonInfo.SetActive(true);
        stroke.color = enableColor;
        button_Image.color = enableColor;
        picture.color = enableColor;
    }

    public void DisableButton() {
        button.enabled = false;
        buttonInfo.SetActive(false);
        stroke.color = disableColor;
        button_Image.color = disableColor;
        picture.color = disableColor;
    }
}
