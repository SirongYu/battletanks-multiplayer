using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


//This function is for players'naming
public class TextTransfer : MonoBehaviour
{
    //this is for player's name
    public TMP_InputField inputField;

    public GameObject currentPanel;

    //this is for networking adress
    public TMP_InputField ipInput;
    //this is for if is only client
    public Toggle toggle;

    private void Start()
    {
        ipInput.text = GameManager.Instance.IpAddress;
    }
    //for saving functions and load scene
    public void OnConfirmButtonClicked()
    {
        GameManager.Instance.PlayerName = inputField.text;
        GameManager.Instance.IpAddress = ipInput.text;
        GameManager.Instance.IsOnlyClient = toggle.isOn;
        SceneManager.LoadScene(GlobalConst.GameScene);
    }
}