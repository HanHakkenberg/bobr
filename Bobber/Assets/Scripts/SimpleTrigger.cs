using UnityEngine;
using UnityEngine.Events;

public class SimpleTrigger : MonoBehaviour {
    [SerializeField]
    private UnityEvent onAwakeEvent;

    [SerializeField]
    private UnityEvent onStartEvent;

    private void Awake() {
            onAwakeEvent.Invoke();
    }

    private void Start() {
            onStartEvent.Invoke();
    }
}
