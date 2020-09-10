using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "setting_data", menuName = "Setting data")]
public class SettingData : ScriptableObject
{
    public bool rememberMe;
    public string userLastLogin;
    public UserData currentUserData;
}
