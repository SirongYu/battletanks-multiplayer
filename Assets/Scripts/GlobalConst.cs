using UnityEngine;

public class GlobalConst 
{
    public static readonly string StartScene = "00StartScene";
    public static readonly string MenuScene = "01MenuScene";
    public static readonly string GameScene = "02MainScene";
    public static readonly string GameOverScene = "03GameOverScene";
    
    
    public static readonly string EnemyTag = "Enemy";
    public static readonly string PlayerTag = "Player";
    public static readonly string TowerTag = "Tower";
    public static readonly int maxEnemyCount = 3;
}

public enum GameObjType
{
       Player,
       Enemy,
       Tower,
       DropItem,
       Bullet,
       DropItemAtk,
       DropItemHp_1,
       DropItemHp_2,
}
public enum DropObjType
{
    Attack,
    AddHp,
}
