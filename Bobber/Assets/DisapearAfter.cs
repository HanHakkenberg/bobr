using UnityEngine;
public class DisapearAfter : MonoBehaviour {
    private float time;
    public float timeToAdd;

    private void Start() {
        time = -timeToAdd;
    }

    public void AddTime() {
        gameObject.SetActive(true);
        if(time > timeToAdd) {
            return;
        }
        time += timeToAdd;
    }

    // Update is called once per frame
    void Update() {
        if(time < 0) {
            gameObject.SetActive(false);
            return;
        }
        time -= Time.deltaTime;
    }
}
