using UnityEngine;
using Mirror;

public class TankGun : NetworkBehaviour
{
    [SerializeField] GameObjType GameObjType;
    [SerializeField] Transform bulletSpawnPoint;
    [SerializeField] int bulletSpeed = 20;
    [SerializeField] int damage = 10;
    //Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isLocalPlayer)
        {
            StartShoot(); 
        }
    }

    public void StartShoot()
    {
        ShootBullet();
        CmdShootBullet();
    }

    void ShootBullet()
    {
        var bt = GameManager.Instance.CreateObjByType(GameObjType.Bullet, bulletSpawnPoint.position, bulletSpawnPoint.rotation, false);
        bt.GetComponent<Bullet>().InitData(GameObjType, damage, bulletSpeed);
    }

    [Command]
    void CmdShootBullet()
    {
        RpcShootBullet();
    }
    [ClientRpc(includeOwner = false)]
    void RpcShootBullet()
    {
        ShootBullet();
    }


}