using UnityEngine;
using Mirror;
using System.Collections.Generic;
using Mirror.BouncyCastle.Utilities.IO.Pem;
using System.Collections;

public class GameControl : NetworkManager
{
    public GameObject dataContr;
    public GameDataSyncScripts dataSyncScripts;
    public Transform towerCreateTrans;
    private bool isCheckHost = false;
    public override void Start()
    {
        base.Start();

        if (GameManager.Instance.IsOnlyClient)
            StartClient();
        else
            StartHost(); 
    }



    //when load server, load this function
    public override void OnStartServer()
    {
        isCheckHost = true;
        //define if it is a server
        GameManager.Instance.isCheckHost = isCheckHost;

        //create a data script and add to networking
        var ins = Instantiate(dataContr);
        NetworkServer.Spawn(ins);
        dataSyncScripts = ins.GetComponent<GameDataSyncScripts>();

        //for delay the enemies creating
        StartCoroutine(DelayCreate());
    }

    private IEnumerator DelayCreate()
    {
        Debug.LogError("start DelayCreate");
        if (dataSyncScripts == null)
        {
            Debug.LogError("dataSyncScripts null");
        }
        if (dataSyncScripts.netIdentity == null)
        {
            Debug.LogError("dataSyncScripts.netIdentity null");
        }
        while (!NetworkServer.active || !dataSyncScripts.netIdentity || !dataSyncScripts.netIdentity.isServer)
            yield return new WaitForSeconds(0.2f);
        Debug.LogError("create");

        //for creating starting enemy
        for (int i = 0; i < GlobalConst.maxEnemyCount; i++)
        {
            dataSyncScripts.CmdCreateEnemy(i);
        }

        //for the enemies' defence tower
        GameManager.Instance.CreateObjByType(GameObjType.Tower, towerCreateTrans.position, Quaternion.identity);
    }

    public override void OnStopServer()
    {
        base.OnStopServer();
    }
    public override void OnStartClient()
    {
        base.OnStartClient();
        //register a sync prefab 
        foreach (var item in GameManager.Instance.objectScript.GetGameObjectDic())
        {
            var prefab = item.Value;
            if (prefab != null && prefab.GetComponent<NetworkIdentity>() != null)
            {
                NetworkClient.RegisterPrefab(prefab);
                
            }
        }
    }
    public override void OnServerAddPlayer(NetworkConnectionToClient conn)
    {
        // for manually generate players

        var createPos = dataSyncScripts.GetCreatePlayerPos();
        GameManager.Instance.createPos = createPos;

        GameObject player = GameManager.Instance.CreateObjByType(GameObjType.Player, createPos, Quaternion.identity);
        NetworkServer.AddPlayerForConnection(conn, player);
    }

}
