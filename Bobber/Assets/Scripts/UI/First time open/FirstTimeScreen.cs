using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FirstTimeScreen : MonoBehaviour {
    public GameObject[] pages;
    public int pageIndex;

    private void Start() {
        for(int i = 0; i < pages.Length; i++) {
            pages[i].gameObject.SetActive(false);
        }
        pages[0].gameObject.SetActive(true);
    }

    void ResetFirstTimeOpen() {
        PlayerPrefs.SetInt("FirstTimeAppOpen", 0); // Set the bool to true
        PlayerPrefs.Save(); // Ensure the change is saved
        Debug.Log("First time app open PlayerPrefs key has been reset");
    }


    public void LastPage() {
        pages[pageIndex].gameObject.SetActive(false);
        pages[pages.Length - 1].gameObject.SetActive(true);
    }

    public void NextPage() {
        pages[pageIndex].gameObject.SetActive(false);
        pageIndex++;
        pages[pageIndex].gameObject.SetActive(true);
    }

    public void ClosePages() {
        FinishTurorial();
        gameObject.SetActive(false);
    }

    void FinishTurorial() {
        PlayerPrefs.SetInt("FirstTimeAppOpen", 1); // Set the bool to true
        PlayerPrefs.Save(); // Ensure the value is saved
        Debug.Log("First time app open set to true");
    }
}
