using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 스테이지클리어 : MonoBehaviour {

    public bool 클리어;
    public bool 중보클리어;

    public float 클리어대기시간;
    private float 대기시간;

    public GameObject 페이드아웃처리;
    public GameObject 클리어화면;

    private int 페이드아웃처리횟수;
    private int 클리어화면횟수;

    // Use this for initialization
    void Start () {

        클리어 = false;
        중보클리어 = false;
        대기시간 = 0.0f;

        페이드아웃처리횟수 = 1;
        클리어화면횟수 = 1;
		
	}
	
	// Update is called once per frame
	void Update () {

        if (클리어 == true)
        {

            if(페이드아웃처리횟수 == 1)
            {
                GameObject exist = Instantiate(페이드아웃처리, transform.position, transform.rotation) as GameObject;
                페이드아웃처리횟수--;
            }

            // 보스 클리어 이벤트.
            대기시간 += Time.deltaTime;
            if(대기시간 >= 클리어대기시간)
            {
                //이벤트 진행.
                GameObject exist = Instantiate(클리어화면, transform.position, transform.rotation) as GameObject;
                Destroy(this.gameObject);
            }
        }

	}

    public void 보스격파()
    {
        클리어 = true;
    }
    public void 중보격파()
    {
        중보클리어 = true;
    }

}
