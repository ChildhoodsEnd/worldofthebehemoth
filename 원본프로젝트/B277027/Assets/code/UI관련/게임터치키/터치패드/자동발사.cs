using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 자동발사 : MonoBehaviour {

    //GameObject.Find("조작함수").GetComponent<자동발사>().오토스위치온(); 으로 스위치 껏다 켰다 가능.

    public bool 오토스위치;
	
	void Update () {

        if (오토스위치 == true)
        {
            GameObject.Find("조작함수").GetComponent<공격>().공격키세트();
        }

    }

    public void 오토스위치온()
    {
        if (오토스위치 == true)
        {
            오토스위치 = false;
        }

        if (오토스위치 == false)
        {
            오토스위치 = true;
        }

    }

}
