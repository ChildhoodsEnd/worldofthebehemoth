using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 카메라무브스위치 : MonoBehaviour {

    public float 설정대기시간;
    private float 대기시간;

    private bool 멈춤스위치;

	// Use this for initialization
	void Start () {

        대기시간 = 0.0f;
        멈춤스위치 = false;
		
	}
	
	// Update is called once per frame
	void Update () {

        if ( 멈춤스위치 == true)
        {
            대기시간 += Time.deltaTime;
            if (대기시간 >= 설정대기시간)
            {
                GameObject.Find("Main Camera").GetComponent<카메라무브>().게임진행상태off();
                
            }

        }

		
	}
    
    void OnCollisionEnter2D(Collision2D col)//스위치가 보스존/이벤트존에 닿았을 경우
    {
        if (col.gameObject.tag == "switch")
        {
            멈춤스위치 = true;
        }
    }

}
