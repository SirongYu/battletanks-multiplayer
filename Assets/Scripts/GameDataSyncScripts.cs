using Mirror;
using System.Collections.Generic;
using UnityEngine;

public class GameDataSyncScripts : NetworkBehaviour
{
    public List<Transform> playerCreatePos = new List<Transform>();

    public Vector3 GetCreatePlayerPos()
    {
        var randIndex = Random.Range(0, playerCreatePos.Count);
        var createPos = playerCreatePos[randIndex].position;
        playerCreatePos.RemoveAt(randIndex);
        return createPos;
    }

    public List<Transform> enemyCreatePos = new List<Transform>();

    public Vector3 GetCreateEnemyPos(int index)
    {
        var endIndex = index % enemyCreatePos.Count;
        var createPos = enemyCreatePos[endIndex].position;
        return createPos;
    }

    private void Start()
    {
        GameManager.Instance.OnEnemyDie += OnEnemyDie;
    }
    private void OnDestroy()
    {
        GameManager.Instance.OnEnemyDie -= OnEnemyDie;
    }
    private void OnEnemyDie(int enemyId)
    {
        if (!GameManager.Instance.isCheckHost) return;
        CmdCreateEnemy(enemyId);
    }
    [Command]
    public void CmdCreateEnemy(int enemyId)
    {
        var createPos = GetCreateEnemyPos(enemyId);
        GameObject enemy = GameManager.Instance.CreateObjByType(GameObjType.Enemy, createPos, Quaternion.identity);
        enemy.GetComponentInChildren<EnemyNetworking>().InitData(enemyId, GameManager.Instance.isCheckHost);
    }
    public void ClientCreateEnemy(int enemyId)
    {
        var createPos = GetCreateEnemyPos(enemyId);
        GameObject enemy = GameManager.Instance.CreateObjByType(GameObjType.Enemy, createPos, Quaternion.identity);
        enemy.GetComponentInChildren<EnemyNetworking>().InitData(enemyId, GameManager.Instance.isCheckHost);
    }

    public override void OnStartServer()
    {
        base.OnStartServer();
        var playerPoint = GameObject.Find("playerSpawnpoints").transform;
        for (int i = 0; i < playerPoint.childCount; i++)
        {
            playerCreatePos.Add(playerPoint.GetChild(i));
        }
        var enemyPoint = GameObject.Find("enemySpawnpoints").transform;
        for (int i = 0; i < enemyPoint.childCount; i++)
        {
            enemyCreatePos.Add(enemyPoint.GetChild(i));
        }
    }
    public override void OnStartClient()
    {
        base.OnStartClient();
        Debug.LogError("OnStartClient");
    }

}
