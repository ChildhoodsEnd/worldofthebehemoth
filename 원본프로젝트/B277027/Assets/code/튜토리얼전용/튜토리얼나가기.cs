using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 튜토리얼나가기 : MonoBehaviour {

    //사실 일정시간 지나면 자동으로 메인화면으로 나가는 함수.

    public float 설정타이머;
    private float 타이머;

	// Use this for initialization
	void Start () {

        타이머 = 0.0f;
		
	}
	
	// Update is called once per frame
	void Update () {

        타이머 += Time.deltaTime;

        if(타이머>=설정타이머)
        {
            Application.LoadLevel("title");
        }

	}
}
