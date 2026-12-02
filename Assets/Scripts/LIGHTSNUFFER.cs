using UnityEngine;
using System.Linq;
using System.Collections.Generic;

public class LIGHTSNUFFER : MonoBehaviour
{
    List<GameObject> lights = new List<GameObject>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Invoke("DIE1", 3f);
    }
    void DIE1()
    {
        foreach(GameObject doomed in GameObject.FindGameObjectsWithTag("DIE").ToList())
        {
            if(doomed.GetComponent<ParticleSystem>() != null)
            {
                doomed.GetComponent<ParticleSystem>().Stop();
            }
            if(doomed.GetComponent<Light>() != null)
            {
                lights.Add(doomed);
            }
        }
    }
    // Update is called once per frame
    void DIE()
    {
        foreach(GameObject doomed in GameObject.FindGameObjectsWithTag("DIE").ToList())
        {
            Destroy(doomed);
        }
    }
    void Update()
    {
        foreach(GameObject doomed in lights)
        {
            if(doomed.GetComponent<Light>().intensity != 0)
            {
                doomed.GetComponent<Light>().intensity -= 0.1f;
            }
        }
    }
}
