using UnityEngine;
using UnityEngine.UI;

public class SetFirstTimeAppOpen : MonoBehaviour {

    void Awake() {
        // Ensure the button component is attached to the same GameObject
        Button button = GetComponent<Button>();
        if(button != null) {
            button.onClick.AddListener(SetFirstTimeOpen);
        } else {
            Debug.LogError("No Button component found on this GameObject");
        }
    }

    void SetFirstTimeOpen() {
        PlayerPrefs.SetInt("FirstTimeAppOpen", 1); // Set the bool to true
        PlayerPrefs.Save(); // Ensure the value is saved
        Debug.Log("First time app open set to true");
    }
}
