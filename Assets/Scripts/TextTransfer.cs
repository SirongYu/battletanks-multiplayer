using UnityEngine;
using TMPro;

public class TextTransfer : MonoBehaviour
{
    public TMP_InputField inputField;
    public TMP_Text targetText;

    public GameObject currentPanel;

    public void OnConfirmButtonClicked()
    {
        if (inputField == null || targetText == null) return;
        targetText.text = inputField.text;

        if (currentPanel != null)
            currentPanel.SetActive(false);
    }
}