using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LoginHandler : PanelObject
{
    [SerializeField]
    private InputField inputUsername;
    [SerializeField]
    private InputField inputPassword;
    [SerializeField]
    private Text textNotifUsername;
    [SerializeField]
    private Text textNotifPassword;
    [SerializeField]
    private Image toggleVisiblePass;
    [SerializeField]
    private Sprite visiblePassOn;
    [SerializeField]
    private Sprite visiblePassOff;
    [SerializeField]
    private Toggle toggleRemember;
    [SerializeField]
    private LoginAPI loginAPI;
    private bool isPassVisible;

    public static LoginHandler Instance { get; private set; }

    private void Awake() {
        if (Instance == null) {
            Instance = this;
        } else {
            Destroy(this);
        }
    }

    public void InitHandler() {
        isPassVisible = false;
        SetToggleVisible(isPassVisible);
        SetOverlayToPanelHandler();
        ClearAllField();
    }

    private void ClearAllField() {
        inputPassword.text = "";
        bool rememberMe = SessionHandler.Instance.RememberMe;
        toggleRemember.isOn = rememberMe;
        if (rememberMe) {
            inputUsername.text = SessionHandler.Instance.UserLastLogin;
        } else {
            inputUsername.text = "";
        }
        textNotifUsername.text = "";
        textNotifPassword.text = "";
    }

    public void OnToggleVisible() {
        isPassVisible = !isPassVisible;
        SetToggleVisible(isPassVisible);
    }

    private void SetToggleVisible(bool isTrue) {
        if (isTrue) {
            inputPassword.contentType = InputField.ContentType.Standard;
            toggleVisiblePass.sprite = visiblePassOn;
        } else {
            inputPassword.contentType = InputField.ContentType.Password;
            toggleVisiblePass.sprite = visiblePassOff;
        }
        inputPassword.ForceLabelUpdate();
    }

    public void Login() {
        bool canLogin = true;
        if(inputUsername.text.Length == 0) {
            textNotifUsername.text = "Please insert your Username";
            canLogin = false;
        } else {
            textNotifUsername.text = "";
        }
        if (inputPassword.text.Length == 0) {
            textNotifPassword.text = "Please insert your Password";
            canLogin = false;
        } else {
            textNotifPassword.text = "";
        }
        if (!canLogin)
            return;
        ToastMessageHandler.Instance.DeactiveToastMessage();
        WWWForm form = new WWWForm();
        form.AddField("username", inputUsername.text);
        form.AddField("password", inputPassword.text);
        //form.AddField("device", "android");
        loginAPI.Login(form, LoginReturnAPI);
    }

    public void LoginReturnAPI(string rawData, bool isSuccess) {
        if (isSuccess) {
            UserData userData = JsonUtility.FromJson<UserData>(rawData);
            SessionHandler.Instance.CurrentUserData = userData;
            SessionHandler.Instance.RememberMe = toggleRemember.isOn;
            SessionHandler.Instance.UserLastLogin = inputUsername.text;
            SessionHandler.Instance.WriteSettingData();
            print(SessionHandler.Instance.CurrentUserData.token);
            StartManager.Instance.LoadMainScene();
        } else {
            if (string.IsNullOrEmpty(rawData)) {
                Message message = JsonUtility.FromJson<Message>(rawData);
                ToastMessageHandler.Instance.ActiveToastMessage("Connection failed", false);
            } else {
                Message message = JsonUtility.FromJson<Message>(rawData);
                ToastMessageHandler.Instance.ActiveToastMessage(message, false);
            }
        }
    }

    public void OnValueChangeUsername() {
        CheckDigitLetterCharacter(inputUsername);
    }

    public void OnValueChangePassword() {
        CheckDigitLetterCharacter(inputPassword);
    }

    private void CheckDigitLetterCharacter(InputField inputField) {
        if (inputField.text.Length > 0) {
            char c = inputField.text[inputField.text.Length - 1];
            if (char.IsDigit(c) || char.IsLetter(c)) {
                return;
            } else {
                CullLastChar(inputField);
            }
        }
    }

    private void CullLastChar(InputField inputField) {
        inputField.text = inputField.text.Substring(0, inputField.text.Length - 1);
    }

    private bool IsValidEmail(string email) {
        try {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        } catch {
            return false;
        }
    }
}
