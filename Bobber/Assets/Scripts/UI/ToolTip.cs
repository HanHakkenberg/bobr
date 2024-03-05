using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ToolTip : MonoBehaviour {
    public GameObject toolTipPanel;
    public TextMeshProUGUI toolTipText;

    private void OnMouseUp() {
        if(!PlayerControllerManager.Instance.IsDragging) {
            ShowTooltip(new Vector2(200, 200), "Bergers are important too"); ;
        }
    }

    public void ShowTooltip(Vector2 position, string text) {
        // Set tooltip text
        toolTipText.text = text;

        // Set tooltip position
        toolTipPanel.transform.position = position;

        // Activate the tooltip panel
        toolTipPanel.SetActive(true);

        // Resize panel based on text size
        LayoutRebuilder.ForceRebuildLayoutImmediate(toolTipPanel.GetComponent<RectTransform>());
    }

    public void HideTooltip() {
        // Deactivate the tooltip panel
        toolTipPanel.SetActive(false);
    }
}
