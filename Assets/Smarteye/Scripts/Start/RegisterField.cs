using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RegisterField : MonoBehaviour
{
    public InputField inputField;
    public Image outline;
    public Text textNotif;

    private Color redColor;
    private Color defaultColor;

    public void Clear() {
        redColor = RegisterHandler.Instance.redColor;
        defaultColor = RegisterHandler.Instance.defaultColor;
        inputField.text = "";
        ClearWarning();
    }

    public void ClearWarning() {
        ToastMessageHandler.Instance.DeactiveToastMessage();
        outline.color = defaultColor;
        textNotif.text = "";
    }

    public void CheckField(bool isFalse, string message) {
        if (isFalse) {
            outline.color = redColor;
            textNotif.text = message;
        }
        RegisterHandler.Instance.SetCanRegister(!isFalse);
    }
}
