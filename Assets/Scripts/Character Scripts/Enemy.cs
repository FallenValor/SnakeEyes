using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Enemy : Combatant
{
    [SerializeField] public List<EnemyType> type = new List<EnemyType>();
    [SerializeField] public TMP_Text HPString;
    [SerializeField] public TMP_Text ArmorString;
    [SerializeField] public TMP_Text CardString;
    [SerializeField] public List<int> waveIndexes = new List<int>(){1, 4, 7};
    public int nextIndex = 0;
    public int enemyCounter = 0;
    public int waveMultiplier = 1;
    GameObject model;
    public ActionIndicator indicator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Initialize();
    }

    // Update is called once per frame
    void Update()
    {
        HPString.text = "Health: " + Health.ToString();
        ArmorString.text = "Armor: " + Armor.ToString();
        
    }
    public void Initialize()
    {
        switch(SceneManager.GetActiveScene().name)
        {
            case "AlphaEnvironment1":
                Init(type);
            break;
            case "AlphaEnvironment2":
                Init(type);
            break;
            case "AlphaEnvironment3":
                Init(type);
            break;
        }
    }
    void Init(List<EnemyType> type)
    {
        StatusText();
        nextIndex = Random.Range(0, type[enemyCounter].actions.Count);
        Health = type[enemyCounter].baseHealth;
        Attack = type[enemyCounter].attack;
        Defense = type[enemyCounter].defense;
        string txt = "";
        switch(type[enemyCounter].actions[nextIndex].action)
        {
            case GameAction.Attack:
            indicator.spriteIndex = 0;
            txt = type[enemyCounter].actions[nextIndex].value.ToString();
            //AttackPose();
            break;
            case GameAction.Shield:
            indicator.spriteIndex = 1;
            txt = type[enemyCounter].actions[nextIndex].value.ToString();
            //AttackAnim();
            break;
        }
        CardString.text = txt;
        if(model != null)
        {
            Destroy(model);
        }
        model = Instantiate(type[enemyCounter].modelPrefab, gameObject.transform);
        model.transform.SetPositionAndRotation(gameObject.transform.position,gameObject.transform.rotation);
    }

    public void Hit()
    {
        model.GetComponent<Animator>().Play("Hit");
    }
    public void Defend()
    {
        //model.GetComponent<Animator>().Play("Defend");
    }
    public void AttackAnim()
    {
        model.GetComponent<Animator>().SetInteger("Action", 2);
    }
    public void PoseFinish()
    {
        model.GetComponent<Animator>().SetInteger("Action", 0);
    }
    public void AttackPose()
    {
        model.GetComponent<Animator>().SetInteger("Action", 1);
    }
}

