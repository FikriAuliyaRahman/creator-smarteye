using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RegisterHandler : PanelObject
{
    [SerializeField]
    private RegisterField inputUsername;
    [SerializeField]
    private RegisterField inputEmail;
    [SerializeField]
    private RegisterField inputPassword;
    [SerializeField]
    private RegisterField inputConfirmPassword;
    [SerializeField]
    private Toggle toggleAgree;
    [SerializeField]
    private RegisterAPI registerAPI;

    private bool canRegister;

    public Color redColor;
    public Color defaultColor;

    public static RegisterHandler Instance { get; private set; }

    private void Awake() {
        if (Instance == null) {
            Instance = this;
        } else {
            Destroy(this);
        }
    }

    public void InitHandler() {
        SetCanRegister(true);
        ClearAllField();
        SetOverlayToPanelHandler();
    }

    public void Register() {
        ToastMessageHandler.Instance.DeactiveToastMessage();
        inputUsername.CheckField(inputUsername.inputField.text.Length == 0, "Fill your username");
        inputEmail.CheckField(!IsValidEmail(inputEmail.inputField.text), "Invalid email");
        inputEmail.CheckField(inputEmail.inputField.text.Length == 0, "Fill your email");
        inputPassword.CheckField(inputPassword.inputField.text.Length < 8, "Password too short");
        inputPassword.CheckField(inputPassword.inputField.text.Length == 0, "Fill your password");
        inputConfirmPassword.CheckField(inputPassword.inputField.text != inputConfirmPassword.inputField.text, "Password did not match");
        //if (!toggleAgree.isOn) {
        //    ToastMessageHandler.Instance.ActiveToastMessage("Agree for user agreement to continue", false);
        //    return;
        //}
        if (!canRegister) {
            return;
        }

        SetCanRegister(false);
        WWWForm form = new WWWForm();
        form.AddField("username", inputUsername.inputField.text);
        form.AddField("email", inputEmail.inputField.text);
        form.AddField("password", inputPassword.inputField.text);
        form.AddField("device[]", "android");
        registerAPI.Register(form, RegisterReturnAPI);
    }

    public void RegisterReturnAPI(string rawData, bool isSuccess) {
        if (isSuccess) {
            ToastMessageHandler.Instance.ActiveToastMessage("Sign up successful, you can now " +
                "sign in using the email and password you provided earlier", true);
            StartManager.Instance.OpenLogin();
        } else {
            try {
                Message message = JsonUtility.FromJson<Message>(rawData);
                if (string.IsNullOrEmpty(rawData)) {
                    ToastMessageHandler.Instance.ActiveToastMessage("Connection failed", false);
                } else {
                    ToastMessageHandler.Instance.ActiveToastMessage(message, false);
                }
            } catch {
                ToastMessageHandler.Instance.ActiveToastMessage(rawData, false);
            }
            
        }
        SetCanRegister(true);
    }

    public void SetCanRegister (bool isTrue) {
        canRegister = isTrue;
    }

    private void ClearAllField() {
        inputUsername.Clear();
        inputEmail.Clear();
        inputPassword.Clear();
        inputConfirmPassword.Clear();
        toggleAgree.isOn = false;
    }

    public void OnValueChangeUsername() {
        CheckDigitLetterCharacter(inputUsername.inputField);
    }

    public void OnValueChangePassword() {
        CheckDigitLetterCharacter(inputPassword.inputField);
    }

    public void OnValueChangeConfirmPassword() {
        CheckDigitLetterCharacter(inputConfirmPassword.inputField);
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
