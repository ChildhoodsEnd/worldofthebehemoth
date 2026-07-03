using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class 잔기게이지 : MonoBehaviour {

    public Slider 잔기확인;

	// Use this for initialization
	void Start () {

        잔기확인.maxValue = GameObject.Find("게임매니저").GetComponent<주인공정보>().기본잔기;
        잔기확인.value = GameObject.Find("플레이어부활위치").GetComponent<player부활>().잔기;

    }
	
	// Update is called once per frame
	void Update () {

        잔기확인.maxValue = GameObject.Find("게임매니저").GetComponent<주인공정보>().기본잔기;
        잔기확인.value = GameObject.Find("플레이어부활위치").GetComponent<player부활>().잔기;

    }
}
