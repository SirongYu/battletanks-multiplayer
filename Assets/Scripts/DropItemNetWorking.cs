using Mirror;
using UnityEngine;

public class DropItemNetWorking : NetworkBehaviour
{
    [SyncVar]
    [SerializeField]
    private DropItemData itemData;
    [SyncVar]
    private bool isTrigger;

    public void InitData(DropItemData dropItemData)
    {
        this.itemData = dropItemData;
        isTrigger = false;
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (isTrigger) return;
        if (collision.gameObject.tag == GlobalConst.PlayerTag)
        {
            if (itemData.dropType == DropObjType.AddHp)
            {
                collision.gameObject.GetComponent<PlayerNetworking>().AddHp(itemData.value, itemData.isValue);
            }
            else
            {
                GameManager.Instance.TowerOnHit(itemData.value, itemData.isValue);
            }
            Destroy(gameObject);
        }
    }
}
