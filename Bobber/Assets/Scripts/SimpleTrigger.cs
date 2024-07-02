using UnityEngine;
using UnityEngine.Events;

public class SimpleTrigger : MonoBehaviour {
    [SerializeField]
    private UnityEvent onAwakeEvent;

    [SerializeField]
    private UnityEvent onStartEvent;

    [SerializeField]
    private UnityEvent onEnableEvent;

    [SerializeField]
    private UnityEvent onDisableEvent;

    private void Awake() {
            onAwakeEvent.Invoke();
    }

    private void Start() {
            onStartEvent.Invoke();
    }

    private void OnEnable() {
        onEnableEvent.Invoke();
    }

    private  void OnDisable() {
        onDisableEvent.Invoke();
    }
}
