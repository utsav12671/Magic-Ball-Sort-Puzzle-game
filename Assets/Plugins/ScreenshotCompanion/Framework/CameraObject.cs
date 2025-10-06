using System;
using UnityEngine;

namespace SC.Framework
{
    [Serializable]
    public class CameraObject
    {
        public GameObject cam;
        [HideInInspector] public bool deleteQuestion = false;
        public KeyCode hotkey = KeyCode.None;
    }
}