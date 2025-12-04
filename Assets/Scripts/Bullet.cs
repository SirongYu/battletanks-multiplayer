using Mirror;
using UnityEngine;

public class Bullet : MonoBehaviour
{

    public float timeout = 5f;
    private GameObjType objType;
    private bool isTrigger = false;

    private int damage;
    private int speed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, timeout);
    }
    public void InitData(GameObjType objType, int damage, int speed)
    {
        isTrigger = false;
        this.objType = objType;
        this.damage = damage;
        this.speed = speed;
    }

    private void Update()
    {
        transform.Translate(transform.forward * Time.deltaTime * speed, Space.World);
    }
    private void OnTriggerEnter(Collider other)
    {
        if (isTrigger) return;

        //bullets shooted by player can only cause damage to enemies tank, which would not hurt players themselves
        if (objType == GameObjType.Player && other.tag == GlobalConst.EnemyTag)
        {
            other.GetComponent<EnemyNetworking>().OnHit(damage);
            isTrigger = true;
            Destroy(gameObject);
        }
        if (objType == GameObjType.Enemy && other.tag == GlobalConst.PlayerTag)
        {
            other.GetComponent<PlayerNetworking>().OnHit(damage);
            isTrigger = true;
            Destroy(gameObject);
        }
    }
}
