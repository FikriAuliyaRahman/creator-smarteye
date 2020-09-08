using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System;

public static class StaticData {
    public static string vrDataPath;
    public static LoginData currentLoginData;
    public static string sceneToLoad;
}

[Serializable]
public class LoginData {
    public string user;
    public string name;
    public string token;
}
