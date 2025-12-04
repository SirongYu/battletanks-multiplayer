using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "GameObjectScript", menuName = "Scriptable Objects/GameObjectScript")]
public class GameObjectScript : ScriptableObject
{
    public List<GameObjectData> gameObjectDatas = new List<GameObjectData>();

    public Dictionary<GameObjType, GameObject> GetGameObjectDic()
    {
        var dic = new Dictionary<GameObjType, GameObject>();
        foreach (var item in gameObjectDatas)
        {
            if (!dic.ContainsKey(item.objType))
            {
                dic.Add(item.objType, item.prefab);
            }
        }
        return dic;
    }
}
