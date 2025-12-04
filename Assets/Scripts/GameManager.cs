using Mirror;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;
using static UnityEngine.EventSystems.EventTrigger;

public class GameManager : SingletonMono<GameManager>
{
	//load player name on tank and show name
	private string playerName;    

	public string PlayerName
	{
		get
		{
			return playerName;
		}
		set
		{
			playerName = value;
		}
	}
    private Dictionary<GameObjType, GameObject> createObjDic = new Dictionary<GameObjType, GameObject>();
	public GameObjectScript objectScript;
	public Vector3 createPos;

	//if is only client
	private bool isOnlyClient = false;
	public bool IsOnlyClient
	{
		set { isOnlyClient = value; }
		get { return isOnlyClient; }
	}


	//this is the ip address for multiplayers
    private string ipAddress = "localhost";
    public string IpAddress
    {
        set { ipAddress = value; }
        get { return ipAddress; }
    }
	public Action<int> OnEnemyDie;
	public Action<int, bool> OnPlayerAddHp;
	public Action<int, bool> OnTowerOnHit;
	private int enemyDieCount;
	public bool isCheckHost;
	public List<DropItemData> dropItemData = new List<DropItemData>();
	public  void AddEnemyDieCount(int enemyId)
	{
		enemyDieCount++;
		OnEnemyDie?.Invoke(enemyId);
    }
    public void PlayerAddHp(int hp, bool isValue)
    {
        OnPlayerAddHp?.Invoke(hp, isValue);
    }
    public void TowerOnHit(int hp, bool isValue)
    {
        OnTowerOnHit?.Invoke(hp, isValue);
    }
    protected override void OnStart()
    {
        base.OnStart();
		createObjDic = objectScript.GetGameObjectDic();
    }

    public GameObject CreateObjByType(GameObjType createType, Vector3 pos, Quaternion rotation, bool isSpawn = true)
	{
		var ins = Instantiate(createObjDic[createType], pos, rotation);
        if (NetworkServer.active && isSpawn)
        {
            NetworkServer.Spawn(ins);
        }
        return ins;
    }

	public DropItemData GetDropItemData()
	{
		var index = UnityEngine.Random.Range(0, dropItemData.Count);
		return dropItemData[index];
    }

	public void StopGame()
	{
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
	Application.Quit();
#endif
    }
}