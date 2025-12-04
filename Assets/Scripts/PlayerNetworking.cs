using Mirror;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerNetworking : NetworkBehaviour
{

    [SyncVar(hook = nameof(HitMessage))]
    [SerializeField] int playerHealth = 100;
    [SerializeField] int maxHp = 100;
    [SerializeField] Color playerColor = Color.white;
    [SerializeField] TMP_Text nameTxt;


    // Naming Stuff
    [SyncVar(hook = nameof(UpdateName))]
    [SerializeField] string playerName = "";
    Vector3 nameOffset = new Vector3(0, .1f, 0);

    // UI Stuff
    [SerializeField]
    private Slider hpSlider;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerHealth = maxHp;
        hpSlider.maxValue = maxHp;
        hpSlider.value = playerHealth;
        Debug.LogError("rerrr" + isServer + isClient);
        CmdSetPlayerName(GameManager.Instance.PlayerName);
        CmdSetPlayerHealth(maxHp);
        if (isLocalPlayer)
        {
            GameManager.Instance.OnPlayerAddHp += AddHp;
            ChaseCamera.player = transform;
        }
        GetComponent<TankController>().enabled = isLocalPlayer;
    }

    [Command]
    void CmdSetPlayerName(string newName)
    {
        //server executtion
        // Server verification and name configuration
        playerName = newName;
    }

    void UpdateName(string oldName, string newName)
    {
        nameTxt.text = newName;
    }

    void HitMessage(int oldHealth, int newHealth)
    {
        Debug.Log("player onhit");
        hpSlider.value = newHealth;
    }
    public void OnHit(int damage)
    {
        //player hurt
        var health = Math.Max(0, playerHealth - damage);
        if (health <= 0)
        {
            Debug.LogError("you  die");
            //resurrect player and set player to starting point
            health = maxHp;
            transform.position = GameManager.Instance.createPos;
        }
        CmdSetPlayerHealth(health);
    }
    public void AddHp(int hp, bool isValue)
    {
        var addValue = isValue ? hp : maxHp * hp / 100;
        var health = Math.Clamp(playerHealth + addValue, 0, maxHp);
        CmdSetPlayerHealth(health);
    }
    [Command]
    void CmdSetPlayerHealth(int playerHealth)
    {
        this.playerHealth = playerHealth;
        RpcHp(playerHealth);
    }
    [ClientRpc]
    private void RpcHp(int hp)
    {
        hpSlider.maxValue = maxHp;
        Debug.Log("player RpcHp");
        hpSlider.value = hp;
    }

    private void OnDestroy()
    {
        if (isLocalPlayer)
            GameManager.Instance.OnPlayerAddHp -= AddHp;
    }
}
