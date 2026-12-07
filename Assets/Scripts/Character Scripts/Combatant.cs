using UnityEngine;
using TMPro;

public class Combatant : MonoBehaviour
{
    private int HP;
    public TMP_Text text;

    public int Health
    {
        get { return HP; }
        set { HP = value; }
    }
    private int AR;

    public int Armor
    {
        get { return AR; }
        set { AR = value; }
    }

    private int AT;

    public int Attack
    {
        get { return AT; }
        set { AT = value; }
    }

    private int DF;

    public int Defense
    {
        get { return DF; }
        set { DF = value; }
    }

    private int frozen;

    public int Frozen
    {
        get { return frozen; }
        set { frozen = value; }
    }
    private int evade;

    public int Evade
    {
        get { return evade; }
        set { evade = value; }
    }
    private bool FS;

    public bool FreshShield
    {
        get { return FS; }
        set { FS = value; }
    }
    private int pray;
    public int Prayer
    {
        get { return pray; }
        set { pray = value; }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void StatusInit()
    {
        Evade = 0;
        Frozen = 0;
        Prayer = 0;
    }
    public void StatusUpdate()
    {
        if(Evade > 0)
        {
            Evade -= 1;
        }
        if(Frozen > 0)
        {
            Frozen -= 1;
        }
        if(FreshShield)
        {
            FreshShield = false;
        }
        else
        {
            Armor /= 2;
        }
        Health -= Prayer;
        StatusText();
    }
    public void StatusText()
    {
        text.text = "";
        if(Evade > 0)
        {
            text.text += "\nEvade: " + evade;
        }
        if(Frozen > 0)
        {
            text.text += "\nFrozen: " + frozen;
        }
        if(Prayer > 0)
        {
            text.text += "\nPrayer: " + pray;
        }
    }
}
