using System.Linq.Expressions;
using UnityEngine.UI;
using UnityEngine;

public class Flash : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Invoke("DIE",1f);
        Invoke("DIE1",0.1f);
    }

    // Update is called once per frame
    void DIE()
    {
        Destroy(this.gameObject);
    }
    void DIE1()
    {
        Destroy(gameObject.GetComponent<Image>());
    }
}
