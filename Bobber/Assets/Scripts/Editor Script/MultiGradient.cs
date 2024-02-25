using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class MultiGradient {
    public List<ColorKey> colorKeys;
    public List<AlphaKey> alphaKeys;

    public MultiGradient() {
        colorKeys = new List<ColorKey>();
        alphaKeys = new List<AlphaKey>();
    }

    public Gradient Evaluate() {
        Gradient gradient = new Gradient();

        GradientColorKey[] colorKeyArray = new GradientColorKey[colorKeys.Count];
        for(int i = 0; i < colorKeys.Count; i++) {
            colorKeyArray[i] = new GradientColorKey(colorKeys[i].color, colorKeys[i].time);
        }

        GradientAlphaKey[] alphaKeyArray = new GradientAlphaKey[alphaKeys.Count];
        for(int i = 0; i < alphaKeys.Count; i++) {
            alphaKeyArray[i] = new GradientAlphaKey(alphaKeys[i].alpha, alphaKeys[i].time);
        }

        gradient.SetKeys(colorKeyArray, alphaKeyArray);
        return gradient;
    }
}

[System.Serializable]
public class ColorKey {
    public Color color;
    public float time;

    public ColorKey(Color color, float time) {
        this.color = color;
        this.time = time;
    }
}

[System.Serializable]
public class AlphaKey {
    public float alpha;
    public float time;

    public AlphaKey(float alpha, float time) {
        this.alpha = alpha;
        this.time = time;
    }
}
