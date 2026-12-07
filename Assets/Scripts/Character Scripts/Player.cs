using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Player : Combatant
{
    public List<Card> cards = new List<Card>();

    public List<Card> deck = new List<Card>();
    public List<Card> discard = new List<Card>();
    [SerializeField] GameObject handMenu;


    public List<GameObject> cardObjs = new List<GameObject>();
    [SerializeField] TMP_Text statuses;

    [SerializeField] GameObject cardObject;

    [SerializeField] public GameObject UIcanvas;

    [SerializeField] float cardSpread = 10;
    [SerializeField] float cardOffsetX = 10;
    [SerializeField] float cardOffsetY = 10;

    [SerializeField] public CardRealizer realizer;


    public int maxHealth = 30;

    public int mana = 0;

    public int manaFill = 1;
    public int manaNext = 0;
    public int manaStartBonus = 0;

    [SerializeField] TMP_Text Manaval;

    [SerializeField] TMP_Text HPval;
    [SerializeField] TMP_Text Armorval;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Health = maxHealth;
        Attack = 1;
        Defense = 1;
        mana = manaFill + manaStartBonus;
        InitializeCards();
    }

    // Update is called once per frame
    void Update()
    {
        Manaval.text = "Mana: " + mana;
        HPval.text = "Health: " + Health + " / " + maxHealth;
        Armorval.text = "Armor: " + Armor;
    }

    public void InitializeCards()
    {
        StatusText();
        EmptyHand();
        Shuffle();
        for(int i = 0; i < 4; i++)
        {
            Draw();
        }
        UpdateCards();
        manaFill = 1;
        mana = manaFill + manaStartBonus;
        Armor = 0;
    }

    public void AddCard(GameAction action, int value, int cost, int multi)
    {
        cards.Add(new Card(action, value * multi, cost * multi));
    }

    public void UpdateCards()
    {
        int counter = 1;
        foreach(GameObject obj in cardObjs)
        {
            Destroy(obj.gameObject);
        }
        foreach(Card card in cards)
        {
            GameObject cd = Instantiate(cardObject, handMenu.transform);
            cd.GetComponent<CardUIObject>().Init(card);
            cardObjs.Add(cd);
            //cd.transform.Translate(new Vector3((counter * cardSpread) + cardOffsetX, cardOffsetY, 0) );
            cd.GetComponent<CardUIObject>().player = this;
            //cd.GetComponent<CardUIObject>().basePos = new Vector3(0,0, 0);
            counter += 1;
            //print(card.action + " " + card.value);
        }
    }
    public void Shuffle()
    {
        for(int i = 0; i < deck.Count; i++)
        {
            int index = Random.Range(0,deck.Count - 1);
            Card temp = deck[index];
            deck[index] = deck[i];
            deck[i] = temp;
        }
    }
    public void RepopulateDeck()
    {
        for(int i = 0; i < discard.Count; i++)
        {
            deck.Add(discard[i]);
        }
        discard.Clear();
        Shuffle();
    }
    public void Draw()
    {
        if(deck.Count == 0)
        {
            if(discard.Count != 0)
            {
                for(int i = 0; i < discard.Count; i++)
                {
                    deck.Add(discard[i]);
                }
                discard.Clear();
                Shuffle();
                cards.Add(deck[0]);
                deck.RemoveAt(0);
            }
            
        }
        else
        {
            cards.Add(deck[0]);
            deck.RemoveAt(0);
        }
    }

    public void EmptyHand()
    {
        for(int i = 0; i < cards.Count; i++)
        {
            Card temp = cards[0];
            temp.played = false;
            cards.RemoveAt(0);
            discard.Add(temp);
        }
        
    }
}
