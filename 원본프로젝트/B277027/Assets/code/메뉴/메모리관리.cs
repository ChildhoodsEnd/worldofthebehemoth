using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 메모리관리 : MonoBehaviour {

    //게임 시작시 메모리/해상도를 관리합니다.

	// Use this for initialization
	void Start () {
        System.GC.Collect();
        
    }
	
}
