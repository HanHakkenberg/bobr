using UnityEngine;

public class CheckFirstTimeAppOpen : MonoBehaviour {
    public bool resetPlayerPref; // Boolean to reset PlayerPrefs



    void Start() {

        if(resetPlayerPref) {
            ResetFirstTimeOpen();
        }

        if(PlayerPrefs.GetInt("FirstTimeAppOpen", 0) == 1) {
            gameObject.SetActive(false); // Disable the target GameObject
        } else {
            Debug.Log("First time app open is not true or key does not exist");
        }
    }

    void ResetFirstTimeOpen() {
        PlayerPrefs.SetInt("FirstTimeAppOpen", 0); // Set the bool to true
        PlayerPrefs.Save(); // Ensure the change is saved
        Debug.Log("First time app open PlayerPrefs key has been reset");
    }
}
