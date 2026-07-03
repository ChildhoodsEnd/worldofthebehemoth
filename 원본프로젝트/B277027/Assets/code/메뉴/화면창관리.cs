using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 화면창관리 : MonoBehaviour {

    public int x;
    public int y;
    public bool full;

    //핸드폰용으로 빌드할 때 사용한다.

	// Use this for initialization
	void Start () {
        Screen.SetResolution(x,y, full);
    }
    
}
