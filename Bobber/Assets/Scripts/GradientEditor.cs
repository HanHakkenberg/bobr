using UnityEngine;
using UnityEngine.UI;
using static DateManager;

public class GradientEditor : BaseEditor {
    public Gradient inputGradient;
    public AnimationCurve animationCurve;
    public RawImage gradientImage;


    public override void Initialize() {
        base.Initialize();
    }

    public override void CountryChanged() {
        base.CountryChanged();
        int newIndex = DateManager.Instance.currentlySelectedCountryIndex;
        if(newIndex == -1) {
            return;
        }

        inputGradient = DateManager.Instance._currentData.gradient;
        animationCurve = DateManager.Instance._currentData.animationCurves[newIndex];
        BlendAndDisplayGradient();

        hasChanged.Invoke();
    }

    public override void RegionChanged() {
        base.RegionChanged();

        int newIndex = DateManager.Instance.currentlySelectedRegionIndex;
        if(newIndex == -1) {
            newIndex = DateManager.Instance.currentlySelectedCountryIndex;
        }
        if(newIndex == -1) {
            return;
        }

        inputGradient = DateManager.Instance._currentData.gradient;
        animationCurve = DateManager.Instance._currentData.animationCurves[newIndex];
        BlendAndDisplayGradient();
        hasChanged.Invoke();
    }

    // Function to blend the input gradient and animation curve
    public void BlendAndDisplayGradient() {
        // Create blended gradient
        Gradient blendedGradient = BlendGradient(inputGradient, animationCurve, 366);

        // Create texture from blended gradient
        Texture2D texture = CreateGradientTexture(blendedGradient);

        // Apply texture to RawImage
        gradientImage.texture = texture;
    }

    Gradient BlendGradient(Gradient input, AnimationCurve curve, int steps) {
        Gradient blendedGradient = new Gradient();
        /*GradientColorKey[] colorKeys = new GradientColorKey[steps];

        for(int i = 0; i < steps; i++) {
            float time = Mathf.Clamp01((float)i / (steps - 1));
            Color colorFromGradient = input.Evaluate(time);
            Color colorFromCurve = curve.Evaluate(time);
            Color blendedColor = Color.Lerp(colorFromGradient, colorFromCurve, colorFromCurve.a);
            colorKeys[i] = new GradientColorKey(blendedColor, time);
        }

        blendedGradient.SetKeys(colorKeys, new GradientAlphaKey[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(1, 1) });*/
        return blendedGradient;
    }

    Texture2D CreateGradientTexture(Gradient gradient) {
        int width = 366; // Width of the gradient texture
        int height = 20; // Height of the gradient texture (adjust as needed)
        Texture2D texture = new Texture2D(width, height);

        // Create gradient texture
        for(int x = 0; x < width; x++) {
            Color color = gradient.Evaluate((float)x / (width - 1));
            for(int y = 0; y < height; y++) {
                texture.SetPixel(x, y, color);
            }
        }

        texture.Apply();
        return texture;
    }
}
