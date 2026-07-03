using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class 사망수표시 : MonoBehaviour {

    private float 점수확인;

    Text t;

    // Use this for initialization
    void Start () {

        점수확인 = GameObject.Find("점수매니저").GetComponent<점수매니저>().사망횟수;

        t = GetComponent<Text>();

    }
	
	// Update is called once per frame
	void Update () {

        점수확인 = GameObject.Find("점수매니저").GetComponent<점수매니저>().사망횟수;

        string 점수 = 점수확인.ToString("0");

        t.text = "DIED : " + 점수;

    }
}
