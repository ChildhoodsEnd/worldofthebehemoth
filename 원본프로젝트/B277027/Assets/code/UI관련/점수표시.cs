using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class 점수표시 : MonoBehaviour {

    private float 점수확인;

    Text t;

    // Use this for initialization
    void Start () {

        점수확인 = GameObject.Find("게임매니저").GetComponent<주인공정보>().얻은점수;

        t = GetComponent<Text>();

    }
	
	// Update is called once per frame
	void Update () {

        점수확인 = GameObject.Find("게임매니저").GetComponent<주인공정보>().얻은점수;

        string 점수 = 점수확인.ToString("000000");

        t.text = "SCORE : " + 점수;

    }
}
