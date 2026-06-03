using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class DocsClass {
    public string[] category;
    public string description;
    public string username;
    public string projectDir;
    public string thumbnail;
    public string priority;
    public float downloadCount;
    public float viewCount;
    public DocsImage[] images;
    public DocsAudio[] audios;
    public string vr_data;
    public string createdAt;
    public string updatedAt;
    public string _id;
    public string title;
    public string passcode;
    public string access_level;
    public string slug;
    public string __v;
}

[Serializable]
public class DocsImage {
    public string directory;
}

[Serializable]
public class DocsAudio {
    public string directory;
}
