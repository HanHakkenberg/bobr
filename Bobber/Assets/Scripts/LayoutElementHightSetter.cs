using UnityEngine;
using UnityEngine.UI;

public class LayoutElementHightSetter : MonoBehaviour
{
    public float heightMinus = 20;
    public LayoutElement toSet;
    public RectTransform toGetHeight;

    void Start()
    {
        toSet.minHeight = toGetHeight.rect.height * heightMinus;
    }
}
