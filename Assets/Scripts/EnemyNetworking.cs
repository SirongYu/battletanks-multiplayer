using Mirror;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EnemyNetworking : NetworkBehaviour
{

    [SyncVar(hook = nameof(HitMessage))]
    [SerializeField] int playerHealth = 100;
    [SerializeField] Color playerColor = Color.white;

    Vector3 nameOffset = new Vector3(0, .1f, 0);

    private int enemyId;

    public void InitData(int enemyId, bool isCheckHost)
    {
        this.enemyId = enemyId;
        GetComponent<EnemyTankController>().enabled = isCheckHost;
    }

    void HitMessage(int oldHealth, int newHealth) {
        if (!isLocalPlayer) return;

        Debug.Log("You are the weakest link and have been voted off the island!");
    }
    public void OnHit(int damage)
    {
        playerHealth = 0;
        //when enemies been defeated, drop random props
        if (playerHealth <= 0)
        {
            GameManager.Instance.AddEnemyDieCount(enemyId);
            CmdCreateDropItem();
            Destroy(gameObject);
        }
    }
    [Command]
    private void CmdCreateDropItem()
    {
        //ramdom dropped props data
        var data = GameManager.Instance.GetDropItemData();
        Debug.Log("ins dropitemData " + data.dropType.ToString() + "  " + data.value + "  " + data.isValue);
        //creating and initialize dropped props
        var insObj = GameManager.Instance.CreateObjByType(data.objType, transform.position, transform.rotation);
        insObj.GetComponent<DropItemNetWorking>().InitData(data);
    }
}
