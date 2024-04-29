using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ImageResizer : MonoBehaviour {
    public Image toUse;

    private void Start() {
        toUse = GetComponent<Image>();


        if(toUse == null) {
            Debug.LogError("I'm Empty!");
        }
    }

    public void ResizeImage() {
        float spriteWidth = toUse.sprite.rect.width;
        float spriteHeight = toUse.sprite.rect.height;

        float aspectRatio = spriteWidth / spriteHeight;

        float currentWidth = toUse.rectTransform.rect.width;
        float currentHeight = toUse.rectTransform.rect.height;

        float newWidth = currentHeight * aspectRatio;

        toUse.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, newWidth);

        Vector2 currentPosition = toUse.rectTransform.localPosition;
        toUse.rectTransform.localPosition = new Vector2(currentPosition.x - (newWidth - currentWidth) / 2f, currentPosition.y);
    }
}
