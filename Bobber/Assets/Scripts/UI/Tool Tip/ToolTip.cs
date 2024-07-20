using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ToolTip : MonoBehaviour {
    [SerializeField] private RectTransform toolTipPanel;
    [SerializeField] private TextMeshProUGUI toolTipText;

    [SerializeField] private float tooltipDuration = 3.0f; // Duration for which the tooltip is shown (in seconds)
    private float tooltipTimer = 0f;

    private void Start() {
        GUIManager.Instance.enebleToolTip += ShowTooltip;
        HideTooltip();
    }

    private void Update() {
        tooltipTimer += Time.deltaTime;
        if(tooltipTimer >= tooltipDuration) {
            HideTooltip();
        }
    }

    public void ShowTooltip(Vector3 position, string text) {
        if(string.IsNullOrEmpty(text)) {
            return;
        }
        toolTipText.text = text;

        // Adjust the position to stay within canvas boundaries
        //position = AdjustPositionToCanvas(position);

        //toolTipPanel.transform.position = position;
        toolTipPanel.gameObject.SetActive(true);

        tooltipTimer = 0f; // Reset the timer
        LayoutRebuilder.ForceRebuildLayoutImmediate(toolTipPanel);
    }

    public void HideTooltip() {
        toolTipPanel.gameObject.SetActive(false);
    }

    private Vector3 AdjustPositionToCanvas(Vector3 position) {
        Canvas canvas = GUIManager.Instance.mainCanvas;
        RectTransform canvasRectTransform = canvas.GetComponent<RectTransform>();
        RectTransform tooltipRectTransform = toolTipPanel.GetComponent<RectTransform>();

        Vector3[] corners = new Vector3[4];
        canvasRectTransform.GetWorldCorners(corners);

        float canvasMinX = corners[0].x;
        float canvasMaxX = corners[2].x;
        float canvasMinY = corners[0].y;
        float canvasMaxY = corners[2].y;

        float tooltipWidth = tooltipRectTransform.rect.width;
        float tooltipHeight = tooltipRectTransform.rect.height;

        // Adjust X position
        if(position.x + tooltipWidth > canvasMaxX) {
            position.x = canvasMaxX - tooltipWidth;
        } else if(position.x < canvasMinX) {
            position.x = canvasMinX;
        }

        // Adjust Y position
        if(position.y + tooltipHeight > canvasMaxY) {
            position.y = canvasMaxY - tooltipHeight;
        } else if(position.y < canvasMinY) {
            position.y = canvasMinY;
        }

        return position;
    }
}