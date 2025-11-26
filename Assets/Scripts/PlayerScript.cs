using Mirror;
using UnityEngine;

public class PlayerScript : NetworkBehaviour
{
    public GameObject FloatingInfo;
    public TextMesh nameText;

    private Material playerMaterialClone;

    [SyncVar(hook = nameof(OnPlayerNameChanged))]
    private string playerName;

    [SyncVar(hook = nameof(OnPlayerColorChanged))]
    private Color playerColor;

    void OnPlayerNameChanged(string oldStr, string newStr)
    {
        if (nameText != null)
            nameText.text = newStr;
    }

    void OnPlayerColorChanged(Color oldCol, Color newCol)
    {
        if (nameText != null)
            nameText.color = newCol;

        var renderer = GetComponent<Renderer>();
        if (renderer == null) return;

        playerMaterialClone = new Material(renderer.material);
        playerMaterialClone.SetColor("_EmissionColor", newCol);
        renderer.material = playerMaterialClone;
    }

    [Command]
    void CmdSetupPlayer(string nameValue, Color colorValue)
    {
        playerName = nameValue;
        playerColor = colorValue;
    }

    public override void OnStartLocalPlayer()
    {
        if (Camera.main != null)
        {
            Camera.main.transform.SetParent(transform);
            Camera.main.transform.localPosition = Vector3.zero;
            Camera.main.transform.localRotation = Quaternion.identity;
        }

        if (FloatingInfo != null)
        {
            FloatingInfo.transform.localPosition = new Vector3(0f, -0.3f, 0.6f);
            FloatingInfo.transform.localScale = new Vector3(0.1f, 0.1f, 1f);
        }

        var tempName = $"Player {Random.Range(1, 999)}";
        var tempColor = new Color(
            Random.Range(0f, 1f),
            Random.Range(0f, 1f),
            Random.Range(0f, 1f),
            1f
        );

        CmdSetupPlayer(tempName, tempColor);
    }

    void Update()
    {
        if (!isLocalPlayer) return;

        float moveX = Input.GetAxis("Horizontal") * Time.deltaTime * 110f;
        float moveZ = Input.GetAxis("Vertical") * Time.deltaTime * 4.0f;

        transform.Rotate(0f, moveX, 0f);
        transform.Translate(0f, 0f, moveZ);
    }

    




}
