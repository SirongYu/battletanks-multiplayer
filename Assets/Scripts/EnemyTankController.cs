using Mirror;
using UnityEngine;
using UnityEngine.AI;

public class EnemyTankController : NetworkBehaviour
{
    public NavMeshAgent navMesh;

    public Transform tarGet;
    public Vector3 targetPos;

    public TankGun tankGun;
    private float fireCd;
    [SerializeField]private float TotalfireCd;
    private void Start()
    {
        navMesh.isStopped = true;
        fireCd = TotalfireCd;
    }
    private void Update()
    {
        fireCd -= Time.deltaTime;

        //interval time for enemy tanks shoot
        if (fireCd <= 0 && tarGet  != null && navMesh.isStopped)
        {
            fireCd = TotalfireCd;
            transform.LookAt(tarGet);
            tankGun.StartShoot();
        }
    }

    private void FixedUpdate()
    {
        GetPlayer();
        var gotoPos = targetPos;
        if (navMesh.isStopped && tarGet != null)
        {
            navMesh.isStopped = false;
            gotoPos = tarGet.position;
            targetPos = gotoPos;
        }
        
        if (Vector3.Distance(targetPos, transform.position) >= navMesh.stoppingDistance)
        {
            navMesh.SetDestination(gotoPos);
        }
        else
        {
            navMesh.isStopped = true;
        }
    }
    private void GetPlayer()
    {
        var colliders = Physics.OverlapSphere(transform.position, 30);
        foreach (var item in colliders)
        {
            if (item.tag == GlobalConst.PlayerTag)
            {
                tarGet = item.transform;
                return;
            }
        }
        tarGet = null;
    }
}
