using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class 익시드게이지표시 : MonoBehaviour {


    public Slider 익시드게이지;
   
    // Use this for initialization
    void Start()
    {

        익시드게이지.maxValue = GameObject.Find("게임매니저").GetComponent<주인공정보>().최대익시드게이지;
        익시드게이지.value = GameObject.Find("게임매니저").GetComponent<주인공정보>().현재익시드게이지;

    }

    // Update is called once per frame
    void Update()
    {

        익시드게이지.value = GameObject.Find("게임매니저").GetComponent<주인공정보>().현재익시드게이지;

    }
}
