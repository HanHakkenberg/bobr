using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Utils : MonoBehaviour{
    public static bool IsAndroid(){
        #if UNITY_IOS
        return false
        #endif
        return true;
    }

    public static bool IsIOS(){
        return !IsAndroid();
    }
}
