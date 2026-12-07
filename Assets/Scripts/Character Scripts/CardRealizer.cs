using System;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using Unity.Collections;
using Unity.VisualScripting;

//using UnityEditor.EditorTools;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.U2D.IK;

public class CardRealizer : MonoBehaviour
{
    [SerializeField] public Player player;
    [SerializeField] public Enemy enemy;
    [SerializeField] GameObject button;
    [SerializeField] GameObject button2;
    [SerializeField] GameObject upgradeCard;
    [SerializeField] GameObject upgradeCardWave;
    [SerializeField] GameObject upgradeCardAdd;
    [SerializeField] GameObject upgradeCardUpgrade;
    public List<GameObject> upgrades = new List<GameObject>();
    public float upgradeSpace = 200;
    [SerializeField] Canvas canvas;
    [SerializeField] GameObject winui;
    [SerializeField] GameObject waveui;
    [SerializeField] List<GameObject> anims;
    [SerializeField] Canvas enemyCanvas;
    [SerializeField] Canvas playerCanvas;
    [SerializeField] GameObject flash;

    int cardIndex = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void EndTurn()
    {
        StartCoroutine(PlayerRealization());
    }

    private void EnemyTurnUpdate()
    {
        enemy.StatusUpdate();
        if(enemy.Health <= 0)
        {
            player.EmptyHand();
            enemy.StatusInit();
            player.StatusInit();
            if (!enemy.waveIndexes.Contains(enemy.enemyCounter))
            {
                enemy.enemyCounter += 1;
                UpgradeShopStart();
            }
            else
            {
                enemy.enemyCounter += 1;
                UpgradeShopStartWave();
            }
            
        }
        else
        {
            string txt = "";
            switch (enemy.type[enemy.enemyCounter].actions[enemy.nextIndex].action)
            {
                case GameAction.Attack:
                    enemy.indicator.spriteIndex = 0;
                    txt = enemy.type[enemy.enemyCounter].actions[enemy.nextIndex].value.ToString();
                    enemy.AttackPose();
                break;
                case GameAction.Shield:
                    enemy.indicator.spriteIndex = 1;
                    txt = enemy.type[enemy.enemyCounter].actions[enemy.nextIndex].value.ToString();
                    enemy.AttackAnim();
                break;
            }
            enemy.CardString.text = txt;
        }
        if(enemy.Health > 0)
        {
            PlayerTurnUpdate();
        }
    }

    private void PlayerTurnUpdate()
    {
        button.SetActive(true);
        button2.SetActive(true);
        if(player.Health <= 0)
        {
            Destroy(FindAnyObjectByType<DontDestroy>());
            SceneManager.LoadScene("Scenes/GameOver");
        }
        if(player.cards.Count > 1)
        {
            player.Draw();
        }
        else
        {
            for(int i = 0; i < 2; i++)
            {
                player.Draw();
            }
        }
        
        player.UpdateCards();
        if(player.manaFill < 6)
        {
            player.manaFill += 1;
        }
        player.mana = player.manaFill + player.manaStartBonus + player.manaNext;
        if(player.manaNext > 0)
        {
            player.manaNext = 0;
        }
        player.StatusUpdate();
    }

    private void EnemyRealization()
    {
        //enemy.PoseFinish();
        if(enemy.Health > 0 && enemy.Frozen == 0)
        {
            switch (enemy.type[enemy.enemyCounter].actions[enemy.nextIndex].action)
            {
                case GameAction.Attack:
                    Attack(enemy, player, enemy.type[enemy.enemyCounter].actions[enemy.nextIndex].value);
                    Instantiate(flash,playerCanvas.transform);
                    //enemy.AttackAnim();
                    break;
                case GameAction.Shield:
                    Shield(enemy, enemy.type[enemy.enemyCounter].actions[enemy.nextIndex].value);
                    break;
                case GameAction.Heal:
                    Heal(enemy, enemy.type[enemy.enemyCounter].actions[enemy.nextIndex].value);
                    break;
            }
            enemy.nextIndex = UnityEngine.Random.Range(0, enemy.type[enemy.enemyCounter].actions.Count);
        }
        EnemyTurnUpdate();
    }

    System.Collections.IEnumerator PlayerRealization()
    {
        button.SetActive(false);
        button2.SetActive(false);
        float delay = 0;
        for (int i = player.cards.Count - 1; i >= 0; i--)
        {
            if (player.cards[i].played)
            {
                switch (player.cards[i].action)
                {
                    case GameAction.Attack:
                        Attack(player, enemy, player.cards[i].value);
                        delay = 0.3f;
                        Instantiate(anims[0],enemyCanvas.transform);
                        enemy.Hit();
                        break;
                    case GameAction.Shield:
                        Shield(player, player.cards[i].value);
                        delay = 0.7f;
                        Instantiate(anims[1],playerCanvas.transform);
                        break;
                    case GameAction.Heal:
                        Heal(player, player.cards[i].value);
                        delay = 1f;
                        Instantiate(anims[2],playerCanvas.transform);
                        break;
                    case GameAction.Feint:
                        Feint(player, enemy, player.cards[i].value);
                        delay = 0.3f;
                        Instantiate(anims[0],enemyCanvas.transform);
                        break;
                    case GameAction.Poison:
                        Poison(player, enemy, player.cards[i].value);
                        delay = 1f;
                        Instantiate(anims[3],enemyCanvas.transform);
                        break;
                    case GameAction.Freeze:
                        Freeze(enemy, player.cards[i].value);
                        delay = 1f;
                        Instantiate(anims[4],enemyCanvas.transform);
                        enemy.StatusText();
                        break;
                    case GameAction.Evade:
                        Evade(player, player.cards[i].value);
                        delay = 1f;
                        Instantiate(anims[6],playerCanvas.transform);
                        player.StatusText();
                        break;
                    case GameAction.Focus:
                        Focus(player, player.cards[i].value);
                        delay = 0.3f;
                        Instantiate(anims[5],playerCanvas.transform);
                        break;
                    case GameAction.Fireball:
                        Fireball(player, enemy, player.cards[i].value);
                        delay = 0.3f;
                        Instantiate(anims[0],enemyCanvas.transform);
                        break;
                    case GameAction.Thunder:
                        Thunder(player, enemy, player.cards[i].value);
                        delay = 0.3f;
                        Instantiate(anims[0],enemyCanvas.transform);
                        break;
                    case GameAction.Prayer:
                        Prayer(enemy, player.cards[i].value);
                        delay = 0.3f;
                        Instantiate(anims[5],enemyCanvas.transform);
                        break;
                }
                yield return new WaitForSeconds(delay);
                Card temp = player.cards[i];
                temp.played = false;
                player.cards.Remove(player.cards[i]);
                player.discard.Add(temp);
                player.UpdateCards();
            }
        }
        yield return new WaitForSeconds(1);
        enemy.PoseFinish();
        yield return new WaitForSeconds(1);
        EnemyRealization();
    }

    void Attack(Combatant attacker, Combatant defender, int val)
    {
        if(defender.Evade == 0)
        {
            int damage = val * attacker.Attack;
            if(defender.Armor > 0)
            {
                if(defender.Armor > damage)
                {
                    defender.Armor -= damage;
                }
                else
                {
                    damage -= defender.Armor;
                    defender.Armor = 0;
                    defender.Health -= damage;
                }
            }
            else
            {
                defender.Health -= damage;
            }
        }
        
    }

    void Feint(Combatant attacker, Combatant defender, int val)
    {
        Shield(attacker, val);
        Attack(attacker,defender, val);
    }

    void Poison(Combatant attacker, Combatant defender, int val)
    {
        if(defender.Evade == 0)
        {
            int damage = val * attacker.Attack;
            defender.Health -= damage;
        }
    }

    void Freeze(Combatant defender, int val)
    {
        defender.Frozen += val;
    }
    void Evade(Combatant defender, int val)
    {
        defender.Evade += val;
    }

    void Focus(Player player, int val)
    {
        player.manaNext = val;
    }

    void Shield(Combatant defender, int val)
    {
        defender.Armor += val * defender.Defense;
        defender.FreshShield = true;
    }
    void Thunder(Combatant attacker, Combatant defender, int val)
    {
        Attack(attacker,defender, val);
        defender.Frozen += val / 4;
    }
    void Fireball(Combatant attacker, Combatant defender, int val)
    {
        if(defender.Armor > 0)
        {
            Attack(attacker,defender, val * 2);
        }
        if(defender.Armor == 0)
        {
            Attack(attacker,defender, val / 2);
        }
    }
    void Prayer(Combatant defender, int val)
    {
        defender.Prayer += val;
    }


    void Heal(Combatant defender, int val)
    {
        if(defender.GetComponent<Player>() != null)
        {
            if(defender.Health + val <= defender.GetComponent<Player>().maxHealth)
            {
                defender.Health += val;
            }
            else
            {
                defender.Health = defender.GetComponent<Player>().maxHealth;
            }
        }
        else
        {
            defender.Health += val;
        }
        
    }

    public void Reload()
    {
        var inScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(inScene.name);
    }
    void UpgradeShopStart()
    {
        player.EmptyHand();
        player.UpdateCards();
        enemy.HPString.text = "";
        enemy.ArmorString.text = "";
        enemy.CardString.text = "";
        enemy.gameObject.SetActive(false);
        button.SetActive(false);
        button2.SetActive(false);
        List<CardUIObject> doomed = FindObjectsByType<CardUIObject>().ToList();
        foreach(CardUIObject cd in doomed)
        {
            Destroy(cd.gameObject);
        }
        for(int i = 0; i < 3; i++)
        {
            var up = Instantiate(upgradeCardWave, player.UIcanvas.transform);
            up.transform.Translate((upgradeSpace * i) - upgradeSpace, 0, 0);
            up.GetComponent<UpgradeUIWave>().controller = this;
            upgrades.Add(up);
        }
    }

    void UpgradeShopStartWave()
    {
        player.EmptyHand();
        player.UpdateCards();
        enemy.HPString.text = "";
        enemy.ArmorString.text = "";
        enemy.CardString.text = "";
        enemy.gameObject.SetActive(false);
        button.SetActive(false);
        button2.SetActive(false);
        List<CardUIObject> doomed = FindObjectsByType<CardUIObject>().ToList();
        foreach(CardUIObject cd in doomed)
        {
            Destroy(cd.gameObject);
        }
        for(int i = 0; i < 3; i++)
        {
            var up = Instantiate(upgradeCard, player.UIcanvas.transform);
            up.transform.Translate((upgradeSpace * i) - upgradeSpace, 0, 0);
            up.GetComponent<UpgradeUI>().controller = this;
            upgrades.Add(up);
        }
    }
    public void AddCardMenu()
    {
        foreach(GameObject obj in upgrades)
        {
            Destroy(obj);
        }
        for(int i = 0; i < 3; i++)
        {
            var up = Instantiate(upgradeCardAdd, player.UIcanvas.transform);
            up.transform.Translate((upgradeSpace * i) - upgradeSpace, 0, 0);
            up.GetComponent<CardUIObject>().player = player;
            up.GetComponent<CardUIObject>().function = 1;
            switch(UnityEngine.Random.Range(1,12))
            {
                case 1:
                up.GetComponent<CardUIObject>().card = new Card(GameAction.Attack, 8, 2);
                break;
                case 2:
                up.GetComponent<CardUIObject>().card = new Card(GameAction.Shield, 8, 2);
                break;
                case 3:
                up.GetComponent<CardUIObject>().card = new Card(GameAction.Heal, 20, 3);
                break;
                case 4:
                up.GetComponent<CardUIObject>().card = new Card(GameAction.Poison, 4, 3);
                break;
                case 5:
                up.GetComponent<CardUIObject>().card = new Card(GameAction.Evade, 1, 1);
                break;
                case 6:
                up.GetComponent<CardUIObject>().card = new Card(GameAction.Freeze, 1, 2);
                break;
                case 7:
                up.GetComponent<CardUIObject>().card = new Card(GameAction.Focus, 2, 1);
                break;
                case 8:
                up.GetComponent<CardUIObject>().card = new Card(GameAction.Feint, 2, 1);
                break;
                case 9:
                up.GetComponent<CardUIObject>().card = new Card(GameAction.Thunder, 4, 2);
                break;
                case 10:
                up.GetComponent<CardUIObject>().card = new Card(GameAction.Fireball, 4, 2);
                break;
                case 11:
                up.GetComponent<CardUIObject>().card = new Card(GameAction.Prayer, 1, 2);
                break;
            }
            upgrades.Add(up);
        }
    }
    public void UpgradeCardMenu()
    {
        foreach(GameObject obj in upgrades)
        {
            Destroy(obj);
        }
        player.RepopulateDeck();
        for(int i = 0; i < player.deck.Count; i++)
        {
            var up = Instantiate(upgradeCardUpgrade, player.UIcanvas.transform);
            up.transform.Translate(0, 300, 0);
            up.transform.Translate((upgradeSpace * (i % 8)) - upgradeSpace * 4, Mathf.Floor(i / 8) * -220, 0);
            up.GetComponent<CardUIObject>().card = player.deck[i];
            up.GetComponent<CardUIObject>().function = 2;
            upgrades.Add(up);
            up.GetComponent<CardUIObject>().player = player;
        }
    }
    public void UpgradeCardMenu2()
    {
        foreach(GameObject obj in upgrades)
        {
            Destroy(obj);
        }
        for(int i = 0; i < player.deck.Count; i++)
        {
            var up = Instantiate(upgradeCardUpgrade, player.UIcanvas.transform);
            up.transform.Translate(0, 300, 0);
            up.transform.Translate((upgradeSpace * (i % 8)) - upgradeSpace * 4, Mathf.Floor(i / 8) * -220, 0);
            up.GetComponent<CardUIObject>().card = player.deck[i];
            up.GetComponent<CardUIObject>().function = 2;
            upgrades.Add(up);
            up.GetComponent<CardUIObject>().player = player;
        }
    }
    public void UpgradeShopEnd()
    {
        foreach(GameObject obj in upgrades)
        {
            Destroy(obj);
        }
        enemy.gameObject.SetActive(true);
        button.SetActive(true);
        button2.SetActive(true);
        player.InitializeCards();
        enemy.Initialize();
    }

    public void WinUI()
    {
        Instantiate(winui,canvas.transform);
        enemy.waveMultiplier += 1;
    }
    public void WaveUI()
    {
        Instantiate(waveui,canvas.transform);
        enemy.waveMultiplier += 1;
    }

    public void CardForMana()
    {
        if(player.mana > 0)
        {
            player.Draw();
            player.mana -= 1;
            player.UpdateCards();
        }
    }
}
