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

    public void EnableButton() {
        button.enabled = true;
        stroke.color = enableColor;
        button_Image.color = enableColor;
        picture.color = enableColor;
    }

    public void DisableButton() {
        button.enabled = false;
        stroke.color = disableColor;
        button_Image.color = disableColor;
        picture.color = disableColor;
    }
}
