using UnityEngine;

public class CheckFirstTimeAppOpen : MonoBehaviour {
    public GameObject targetObject; // Assign the GameObject to be disabled in the inspector
    public bool resetPlayerPref; // Boolean to reset PlayerPrefs



    void Start() {

        if(resetPlayerPref) {
            ResetFirstTimeOpen();
        }
        
        if(PlayerPrefs.GetInt("FirstTimeAppOpen", 0) == 1) {
            if(targetObject != null) {
                targetObject.SetActive(false); // Disable the target GameObject
                Debug.Log("Target object disabled because 'First time app open' is true");
            } else {
                Debug.LogError("Target object is not assigned in the inspector");
            }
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
