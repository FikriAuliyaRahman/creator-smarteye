using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "vr_data", menuName = "VR data")]
public class VrData : ScriptableObject {
    public string unitName;
    public string bgm;
    public string mapTexture;
    public List<RoomComponent> roomList = new List<RoomComponent>();
    public Tutorial tutorial;

    [Serializable]
    public class RoomComponent {
        public string roomTexture;
        public string roomName;
        public string roomDescription;
        public List<RoomAudio> roomAudio = new List<RoomAudio>();
        public Vector3 roomRotation;
        public Vector2 roomMapPosition;
        public string roomMapTexture;
        public float compassNorth;
        public List<RoomButton> roomButton = new List<RoomButton>();
        public List<RoomInfo> roomInfo = new List<RoomInfo>();
        public List<ImageSlidePopup> imageSlidePopup = new List<ImageSlidePopup>();
        public List<VideoSlidePopup> videoSlidePopup = new List<VideoSlidePopup>();

        public RoomComponent(RoomComponent room) {
            roomTexture = room.roomTexture;
            roomName = room.roomName;
            roomDescription = room.roomDescription;
            roomAudio = room.roomAudio;
            roomRotation = room.roomRotation;
            roomMapPosition = room.roomMapPosition;
            roomMapTexture = room.roomMapTexture;
            for (int i = 0; i < room.roomButton.Count; i++) {
                roomButton.Add(room.roomButton[i]);
            }
            for (int i = 0; i < room.roomInfo.Count; i++) {
                roomInfo.Add(room.roomInfo[i]);
            }
        }

        public RoomComponent() {

        }
    }

    [Serializable]
    public class RoomButton {
        public int roomTargetIndex;
        public string icon = "icon-1.png";
        public float size = 1.0f;
        public bool hovered = true;
        public Vector3 buttonRotation;
    }

    [Serializable]
    public class RoomInfo {
        public string icon = "icon-2.png";
        public float size = 1.0f;
        public bool hovered = true;
        public string title;
        public string audio;
        [TextArea]
        public string info;
        public Vector3 buttonRotation;
    }

    [Serializable]
    public class VideoSlidePopup {
        public string icon = "icon-4.png";
        public float size = 1.0f;
        public bool hovered = true;
        public Vector3 iconRotation;
        public VideoContent content = new VideoContent();

        public void CopyData(VideoSlidePopup dataCopy) {
            icon = dataCopy.icon;
            size = dataCopy.size;
            iconRotation = dataCopy.iconRotation;
            content.CopyData(dataCopy.content);
        }
    }

    [Serializable]
    public class ImageSlidePopup {
        public string icon = "icon-3.png";
        public float size = 1.0f;
        public bool hovered = true;
        public Vector3 iconRotation;
        public ImageContent content = new ImageContent();

        public void CopyData(ImageSlidePopup dataCopy) {
            icon = dataCopy.icon;
            size = dataCopy.size;
            iconRotation = dataCopy.iconRotation;
            content.CopyData(dataCopy.content);
        }
    }

    [Serializable]
    public class RoomAudio {
        public string url;
        public float volume;
        public bool isLoop;
    }

    [Serializable]
    public class VideoContent {
        public string title;
        public List<VideoSlide> slides = new List<VideoSlide>();

        public void CopyData(VideoContent dataCopy) {
            slides.Clear();
            title = dataCopy.title;
            if(dataCopy.slides.Count == 0) {
                VideoSlide slide = new VideoSlide();
                slides.Add(slide);
                return;
            }
            for (int i = 0; i < dataCopy.slides.Count; i++) {
                VideoSlide slide = new VideoSlide();
                slide.description = dataCopy.slides[i].description;
                slide.videoURL = dataCopy.slides[i].videoURL;
                slide.videoId = dataCopy.slides[i].videoId;
                slides.Add(slide);
            }
        }
    }

    [Serializable]
    public class VideoSlide {
        public string description;
        public string videoURL;
        public string videoId;
    }

    [Serializable]
    public class ImageContent {
        public string title;
        public List<ImageSlide> slides = new List<ImageSlide>();

        public void CopyData(ImageContent dataCopy) {
            slides.Clear();
            title = dataCopy.title;
            if (dataCopy.slides.Count == 0) {
                ImageSlide slide = new ImageSlide();
                slides.Add(slide);
                return;
            }
            for (int i = 0; i < dataCopy.slides.Count; i++) {
                ImageSlide slide = new ImageSlide();
                slide.caption = dataCopy.slides[i].caption;
                slide.imgUrl = dataCopy.slides[i].imgUrl;
                slides.Add(slide);
            }
        }
    }

    [Serializable]
    public class ImageSlide {
        public string imgUrl;
        public string caption;
    }

    [Serializable]
    public class Tutorial {
        public bool isEnable;
        public List<TutorialSlide> tutorialSlidePopup = new List<TutorialSlide>();
    }

    [Serializable]
    public class TutorialSlide {
        public string title;
        public string description;
        public string textureUrl;
    }

    [Serializable]
    public class VideoId {
        public string url;
    }

    public void SetNew(string _unitName) {
        unitName = _unitName;
        bgm = "";
        mapTexture = "";
        roomList = new List<RoomComponent>();
        tutorial = new Tutorial();
    }
}







