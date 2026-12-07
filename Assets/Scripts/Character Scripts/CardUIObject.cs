using TMPro;
using Unity.Collections;
//using UnityEditor.Playables;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using System.Collections.Generic;
using UnityEngine.InputSystem.EnhancedTouch;

public class CardUIObject : MonoBehaviour
{
    public Card card;
    public Player player;
    int offset = 0;
    //public Vector3 basePos;
    [SerializeField] TMP_Text nameText;
    [SerializeField] TMP_Text buttonText;

    [SerializeField] TMP_Text valueText;

    [SerializeField] TMP_Text descriptionText;

    //[SerializeField] TMP_Text costText;

    //[SerializeField] Sprite cardSpriteAttack;
    //[SerializeField] Sprite cardSpriteShield;

    [SerializeField] GameObject cardImage;
    [SerializeField] GameObject cardColor;
    [SerializeField] GameObject cardBorder;
    [SerializeField] GameObject cardCost;
    [SerializeField] GameObject cardTooltips;

    [SerializeField] List<Color> cardSpriteColors;
    [SerializeField] List<Sprite> cardSpriteSymbols;
    [SerializeField] List<Sprite> cardSpriteDecos;
    [SerializeField] List<Sprite> cardSpriteCosts;
    [SerializeField] List<Sprite> cardSpriteValues;
    [SerializeField] Sprite cardSpriteCircle;
    [SerializeField] Sprite cardSpriteBorder;
    public int function = 0;
    bool played = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //basePos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        //transform.position = basePos; //new Vector3((basePos.x - transform.position.x) / 8, (basePos.y - transform.position.y) / 8,(basePos.z - transform.position.z) / 8);
        int valChange = 1;
        switch (card.action)
        {
            case GameAction.Attack:
                nameText.text = "Attack";
                descriptionText.text = "Attack - Attack enemy for " + (card.value * valChange).ToString() + " points of health.";
                cardImage.GetComponent<UnityEngine.UI.Image>().sprite = cardSpriteSymbols[0];
                cardColor.GetComponent<UnityEngine.UI.Image>().color = cardSpriteColors[0];
                valChange = player.Attack;
                break;
            case GameAction.Shield:
                nameText.text = "Shield";
                descriptionText.text = "Shield - Defend from attack for " + (card.value * valChange).ToString() + " points of shield.";
                cardImage.GetComponent<UnityEngine.UI.Image>().sprite = cardSpriteSymbols[1];
                cardColor.GetComponent<UnityEngine.UI.Image>().color = cardSpriteColors[1];
                valChange = player.Defense;
                break;
            case GameAction.Heal:
                nameText.text = "Heal";
                descriptionText.text = "Heal - Gain " + (card.value * valChange).ToString() + " points of health.";
                cardImage.GetComponent<UnityEngine.UI.Image>().sprite = cardSpriteSymbols[4];
                cardColor.GetComponent<UnityEngine.UI.Image>().color = cardSpriteColors[3];
                break;
            case GameAction.Poison:
                nameText.text = "Poison";
                descriptionText.text = "Poison - Deal " + (card.value * valChange).ToString() + " points of true damage. (This damage is not stopped by shield)";
                cardImage.GetComponent<UnityEngine.UI.Image>().sprite = cardSpriteSymbols[2];
                cardColor.GetComponent<UnityEngine.UI.Image>().color = cardSpriteColors[0];
                valChange = player.Attack;
                break;
            case GameAction.Freeze:
                nameText.text = "Freeze";
                descriptionText.text = "Freeze - Enemy cannot perform attack for this turns.";
                cardImage.GetComponent<UnityEngine.UI.Image>().sprite = cardSpriteSymbols[3];
                cardColor.GetComponent<UnityEngine.UI.Image>().color = cardSpriteColors[2];
                break;
            case GameAction.Feint:
                nameText.text = "Feint";
                descriptionText.text = "Feint - Attack enemy for " + (card.value * valChange).ToString() + " points of health and Defend from attack for " + (card.value * valChange).ToString() + " points of shield.";
                cardImage.GetComponent<UnityEngine.UI.Image>().sprite = cardSpriteSymbols[0];
                cardColor.GetComponent<UnityEngine.UI.Image>().color = cardSpriteColors[1];
                break;
            case GameAction.Evade:
                nameText.text = "Evade";
                descriptionText.text = "Evade - Avoid incoming enemy attack and negates all damage for this turn.";
                cardImage.GetComponent<UnityEngine.UI.Image>().sprite = cardSpriteSymbols[6];
                cardColor.GetComponent<UnityEngine.UI.Image>().color = cardSpriteColors[3];
                break;
            case GameAction.Focus:
                nameText.text = "Focus";
                descriptionText.text = "Focus - You will recieve "+ (card.value * valChange).ToString() + " additional mana next turn.";
                cardImage.GetComponent<UnityEngine.UI.Image>().sprite = cardSpriteSymbols[5];
                cardColor.GetComponent<UnityEngine.UI.Image>().color = cardSpriteColors[4];
                break;
            case GameAction.Thunder:
                nameText.text = "Thunder";
                descriptionText.text = "Thunder - Attack enemy for "+ (card.value).ToString() + " points of damage, and freeze them for " + (card.value / 4).ToString() + " turns.";
                cardImage.GetComponent<UnityEngine.UI.Image>().sprite = cardSpriteSymbols[8];
                cardColor.GetComponent<UnityEngine.UI.Image>().color = cardSpriteColors[0];
                valChange = player.Attack;
                break;
            case GameAction.Fireball:
                nameText.text = "Fireball";
                descriptionText.text = "Fireball - Attack the enemy for "+ (card.value * valChange * 2).ToString() + " damage if the enemy has armor, but for " + (card.value * valChange / 2).ToString() + " damage if the enemy has none.";
                cardImage.GetComponent<UnityEngine.UI.Image>().sprite = cardSpriteSymbols[7];
                cardColor.GetComponent<UnityEngine.UI.Image>().color = cardSpriteColors[0];
                valChange = player.Attack;
                break;
            case GameAction.Prayer:
                nameText.text = "Prayer";
                descriptionText.text = "Prayer - Adds "+ (card.value).ToString() + " Prayer point(s) to enemy. Enemy takes as much damage as they have prayer points every turn until the end of the battle.";
                cardImage.GetComponent<UnityEngine.UI.Image>().sprite = cardSpriteSymbols[9];
                cardColor.GetComponent<UnityEngine.UI.Image>().color = cardSpriteColors[2];
                break;

        }
        valueText.text = (card.value * valChange).ToString();
        cardCost.GetComponent<UnityEngine.UI.Image>().sprite = cardSpriteCosts[card.cost - 1];
        if (card.played)
        {
            if(offset < 50)
            {
                if(50 - offset > 0.01)
                {
                    transform.Translate(new Vector3(0, (50 - offset) / 2, 0));
                    offset += (50 - offset) / 2;
                }
            }
            buttonText.text = "Recall";
        }
        if (!card.played)
        {
            if(offset > 0)
            {
                if(offset - 0 > 0.01)
                {
                    transform.Translate(new Vector3(0, -(offset - 0) / 2, 0));
                    offset -= (offset - 0) / 2;
                }
            }
            buttonText.text = "Play";
        }
    }

    public void Init(Card cd)
    {
        card = cd;
    }

    public void OnClick()
    {
        switch(function)
        {
            case 0:
                if (!card.played)
                {
                    if (FindAnyObjectByType<Player>().mana >= card.cost)
                    {
                        
                        buttonText.text = "Recall";
                        card.played = true;
                        FindAnyObjectByType<Player>().mana -= card.cost;
                    }
                }
                else
                {
                    buttonText.text = "Play";
                    card.played = false;
                    FindAnyObjectByType<Player>().mana += card.cost;
                }
            break;
            case 1:
                player.deck.Add(card);
                player.realizer.UpgradeShopEnd();
            break;
            case 2:
                if(!card.upgraded)
                {
                    switch(card.action)
                    {
                        case GameAction.Attack:
                        case GameAction.Shield:
                        case GameAction.Poison:
                        case GameAction.Feint:
                        case GameAction.Fireball:
                        case GameAction.Thunder:
                        card.value += 2;
                        break;
                        case GameAction.Heal:
                        card.value += 5;
                        card.cost -= 1;
                        break;
                        case GameAction.Evade:
                        case GameAction.Freeze:
                        case GameAction.Focus:
                        case GameAction.Prayer:
                        card.value += 1;
                        break;

                    }
                    card.upgraded = true;
                    player.realizer.UpgradeShopEnd();
                }
            break;
        }
        
    }

    void OnDestroy()
    {
        int numChildren = transform.childCount;
        for (int i = numChildren - 1; i > 0; i--)
        {
            Destroy(transform.GetChild(i).gameObject);
            //Debug.Log("I AM DESTROYING!!!");
        }
    }
    /*
    void MouseChecker()
    {
        var pos = Camera.main.ScreenToWorldPoint(new Vector3(Mouse.current.position.ReadValue().x, Mouse.current.position.ReadValue().y,10));
        if(pos.x > gameObject.transform.position.x - 2 &&
        pos.x < gameObject.transform.position.x + 2 &&
        pos.y < gameObject.transform.position.y + 2 &&
        pos.y > gameObject.transform.position.y - 2)
        {
            gameObject.transform.Translate(2,0,0);

        }
                    print(pos);
    }
    */

    public void ShowTooltips()
    {
        cardTooltips.SetActive(true);
    }
    public void HideTooltips()
    {
        cardTooltips.SetActive(false);
    }
}
