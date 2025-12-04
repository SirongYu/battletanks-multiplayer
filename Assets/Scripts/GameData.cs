using System;
using UnityEngine;

public class GameData
{
    
}
[Serializable]
public class GameObjectData
{
    public GameObjType objType;
    public GameObject prefab;
}

[Serializable]
public class DropItemData
{
    public DropObjType dropType;
    public int value;
    public bool isValue;
    public GameObjType objType;
}
