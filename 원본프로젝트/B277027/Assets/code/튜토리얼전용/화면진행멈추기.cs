using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 화면진행멈추기 : MonoBehaviour {

    //대화창이 나타나면 화면 진행을 멈춥니다.

	// Use this for initialization
	void Start () {

        GameObject.Find("Main Camera").GetComponent<카메라무브>().게임진행상태off();
        //시작하자마자 멈춥니다.

    }
	
}
