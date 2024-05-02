using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GraphEditor : BaseEditor
{
    public RectTransform graphContainer;
    public Padding padding;
    public RectTransform graphPointPrefab;

    void Awake() {
        graphContainer = GetComponent<RectTransform>();

        if(graphContainer == null) {
            Debug.LogError("I'm Empty!");
        }
    }

    public void SetMapGraph(Keyframe[] _keyframes) {
        ClearMapGraph();

        Keyframe firstKey = new Keyframe();
        for(int i = 0; i < _keyframes.Length; i++) {
            if(i == 0) {
                CreateGraph(_keyframes[i], firstKey, false);
                firstKey = _keyframes[i];
            } else {
                CreateGraph(_keyframes[i], firstKey, true);
                firstKey = _keyframes[i];
            }
        }
    }

    public void ClearMapGraph() {
        foreach(Transform child in graphContainer.transform) {
            Destroy(child.gameObject);
        }
    }

    float maxTime = 365f;
    float maxValue = 1;

    public void CreateGraph(RectTransform _graphContainer, Keyframe[] _keyframes, bool[] connectPoints) {
        // Create points at keyframe positions
        for(int i = 0; i < _keyframes.Length; i++) {
            // Normalize time and value
            float normalizedTime = _keyframes[i].time / maxTime;
            float normalizedValue = _keyframes[i].value / maxValue;

            // Calculate anchored position relative to the graph container size
            float x = normalizedTime * (_graphContainer.rect.width);
            float y = normalizedValue * (_graphContainer.rect.height);

            CreatePoint(new Vector2(x - padding.left, y - padding.bottom), _graphContainer);

            // Draw line
            if(i > 0) {
                if(connectPoints == null || connectPoints[i]) {

                    Vector2 previousPosition = new Vector2(
                        _keyframes[i - 1].time / maxTime * (_graphContainer.rect.width),
                        _keyframes[i - 1].value / maxValue * (_graphContainer.rect.height)
                    );

                    DrawLine(previousPosition, new Vector2(x, y), _graphContainer);
                }
            }
        }
    }

    public void CreateGraph(Keyframe _keyframe, Keyframe _previousKeyframe, bool connectPoints) {
        // Normalize time and value for the current keyframe
        float normalizedTime = _keyframe.time / maxTime;
        float normalizedValue = _keyframe.value / maxValue;

        // Calculate anchored position relative to the graph container size for the current keyframe
        float x = normalizedTime * (graphContainer.rect.width);
        float y = normalizedValue * (graphContainer.rect.height);

        CreatePoint(new Vector2(x - padding.left, y - padding.bottom), graphContainer);

        // Draw line if previous keyframe exists and connectPoints is true
        if(connectPoints) { // Check if _previousKeyframe is not null
            Vector2 previousPosition = new Vector2(
                _previousKeyframe.time / maxTime * (graphContainer.rect.width),
                _previousKeyframe.value / maxValue * (graphContainer.rect.height)
            );

            DrawLine(previousPosition, new Vector2(x, y), graphContainer);
        }
    }

    private void CreatePoint(Vector2 _anchoredPosition, RectTransform _graphContainer) {
        // Instantiate point prefab
        RectTransform point = Instantiate(graphPointPrefab, _graphContainer);

        // Set anchored position
        point.anchoredPosition = _anchoredPosition;
    }

    private void DrawLine(Vector2 startPos, Vector2 endPos, RectTransform _graphContainer) {
        GameObject line = new GameObject("Line", typeof(Image));
        line.transform.SetParent(_graphContainer, false);
        Image lineImage = line.GetComponent<Image>();
        lineImage.color = Color.black;

        RectTransform lineRect = line.GetComponent<RectTransform>();
        lineRect.SetAsFirstSibling();

        // Calculate direction and distance
        Vector2 direction = (endPos - startPos).normalized;
        float distance = Vector2.Distance(startPos, endPos);

        // Set line size and position
        lineRect.sizeDelta = new Vector2(distance, 2f);
        lineRect.anchoredPosition = startPos + direction * distance * 0.5f;
        lineRect.localEulerAngles = new Vector3(0, 0, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);

        // Adjust position to start from the bottom left
        lineRect.anchorMin = Vector2.zero;
        lineRect.anchorMax = Vector2.zero;
        lineRect.pivot = Vector2.zero;
        lineRect.anchoredPosition = startPos;
    }
}

[System.Serializable]
public class Padding {
    public int top = 0;
    public int left = 0;
    public int right = 0;
    public int bottom = 0;
}
