using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class URLOpener : MonoBehaviour
{
    public string url = "https://paypal.me/hanhakkenberg";

    public void OpenURL() {
        Application.OpenURL(url);
    }
}
