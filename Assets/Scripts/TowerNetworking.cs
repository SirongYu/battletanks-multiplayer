using Mirror;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TowerNetworking : NetworkBehaviour
{

    [SyncVar(hook = nameof(HitMessage))]
    [SerializeField] int towerHealth = 100;
    [SerializeField] int maxTowerHealth = 100;

    // UI Stuff
    [SerializeField]
    private Slider hpSlider;
    void Awake()
    {
        hpSlider.maxValue = towerHealth;
        hpSlider.value = towerHealth;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameManager.Instance.OnTowerOnHit += OnHit;

    }

    public void OnHit(int damage, bool isValue)
    {

        //defence tower damage caculating and sync data
        var addValue = isValue ? damage : maxTowerHealth * damage / 100;
        var hp = Math.Clamp(towerHealth - addValue, 0, maxTowerHealth);
        CmdSetPlayerHealth(hp);
    }
    void HitMessage(int oldHealth, int newHealth)
    {
        //when the hp of defence tower been clear, players win and game end
        hpSlider.value = towerHealth;
        if (towerHealth <= 0)
        {
            SceneManager.LoadScene(GlobalConst.GameOverScene);
        }
    }
    [Command]
    void CmdSetPlayerHealth(int health)
    {
        towerHealth = health;
    }

    private void OnDestroy()
    {
            GameManager.Instance.OnTowerOnHit -= OnHit;
    }
}
