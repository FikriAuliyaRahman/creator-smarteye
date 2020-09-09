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
        ClearAllField();
        SetOverlayToPanelHandler();
    }

    public void Register() {
        SetCanRegister(true);
        inputUsername.CheckField(inputUsername.inputField.text.Length == 0, "Fill your username");
        inputEmail.CheckField(!IsValidEmail(inputEmail.inputField.text), "Invalid email");
        inputEmail.CheckField(inputEmail.inputField.text.Length == 0, "Fill your email");
        inputPassword.CheckField(inputPassword.inputField.text.Length < 8, "Password too short");
        inputPassword.CheckField(inputPassword.inputField.text.Length == 0, "Fill your password");
        inputConfirmPassword.CheckField(inputPassword.inputField.text != inputConfirmPassword.inputField.text, "Password not match");
        if (!toggleAgree.isOn) {
            return;
        }
        if (!canRegister) {
            return;
        }
        print("awwawa");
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
