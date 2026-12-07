using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ActionIndicator : MonoBehaviour
{
    [SerializeField] Image img;
    [SerializeField] List<Sprite> imgList;
    [SerializeField] Enemy enm;
    public int spriteIndex = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        this.gameObject.transform.Rotate(0,0,-4.5f);
    }

    // Update is called once per frame
    void Update()
    {
        img.GetComponent<Image>().sprite = imgList[spriteIndex];
        this.gameObject.transform.Rotate(0,0,MathF.Sin(Time.time * 2) / 10);
    }
}
