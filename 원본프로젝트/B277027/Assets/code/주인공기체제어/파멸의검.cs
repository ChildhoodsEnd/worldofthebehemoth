using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 파멸의검 : MonoBehaviour {//회전하면서 적을 베어넘깁니다.

    private float x;
    private float y;
    private float z;

    public float 대기시간설정;
    public float 회전각도;

    private float 타이머;

	// Use this for initialization
	void Start () {

        타이머 = 0.0f;
		
	}
	
	// Update is called once per frame
	void Update () {

        
            x = GameObject.Find("게임매니저").GetComponent<주인공정보>().주인공위치x;
            y = GameObject.Find("게임매니저").GetComponent<주인공정보>().주인공위치y;
            z = GameObject.Find("게임매니저").GetComponent<주인공정보>().주인공위치z;//게임매니저에서 정보를 받아온다.


        this.transform.position = new Vector3(x,y,z);//그 후 주인공 중심으로 이동한다.

        타이머 += Time.deltaTime;
        if (타이머 >= 대기시간설정)
        {
            this.transform.Rotate(new Vector3(0.0f, 0.0f, 회전각도), Space.Self);
        }

    }
}
