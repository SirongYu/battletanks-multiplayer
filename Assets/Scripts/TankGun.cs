using UnityEngine;
using Mirror;

public class TankGun : NetworkBehaviour
{
    [SerializeField] Transform bulletPrefab;
    [SerializeField] Transform bulletSpawnPoint;
    [SerializeField] float bullet = 20f;
    //Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            ShootBullet();
            CmdShootBullet();
        }

    }

    void ShootBullet()
    {
        Instantiate(bulletPrefab, bulletSpawnPoint.position, bulletSpawnPoint.rotation);
    }

    [Command]
    void CmdShootBullet()
    {
        RpcShootBullet();
    }
    [ClientRpc(includeOwner = false)]
    void RpcShootBullet()
    {

    }


}