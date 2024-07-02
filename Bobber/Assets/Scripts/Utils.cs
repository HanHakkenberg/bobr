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

    public static char NewLineCharacter() {
        return Utils.IsIOS() ? '\n' : '\r';
    }

    public static string NewLineString() {
        return Utils.IsIOS() ? "\r" : "\n";
    }
}
