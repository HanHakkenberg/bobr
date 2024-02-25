using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class SelectionTrigger : MonoBehaviour
{
        public UnityEvent onSelected;

    private void OnMouseDown()
    {
        onSelected.Invoke();
    }
}