using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class player부활 : MonoBehaviour {

    //플레이어 리젠을 담당합니다.
    //게임오버 또한 담당하고 있습니다.

    private bool 플레이어죽음 = false;
    public float 부활시간;
    private float 부활시간1;
    public float 게임오버시간;
    
    public float 잔기;
    public float 목숨감소속도;
    private float 목숨감소;
    private float 목숨증가;

    public GameObject player;
    public GameObject 페이드아웃처리;

    private int 페이드아웃횟수;
    private float 최대잔기;

    private bool 잔기회복중;


    // Use this for initialization
    void Start () {

        잔기 = GameObject.Find("게임매니저").GetComponent<주인공정보>().기본잔기;//주인공정보에서 받아온다.
        최대잔기 = 잔기;

        플레이어죽음 = false;
        잔기회복중 = false;
        부활시간1 = 0.0f;
        페이드아웃횟수 = 1;

        목숨감소 = 0.0f;
        목숨증가 = 0.0f;
		
	}
	
	// Update is called once per frame
	void Update () {

        if(플레이어죽음 == false)
        {
            목숨감소 = 0.0f;//평소엔 0이다.
        }

        if(잔기회복중 == false)
        {
            목숨증가 = 0.0f;
        }

        if (잔기 > 최대잔기)//잔기 수치가 기본 잔기 수치보다 커지면 최대잔기 수치로 고정된다.
        {
            잔기 = 최대잔기;
        }

       
        if (0.25 >= 잔기)
        {
            게임오버처리();
        }


        if (플레이어죽음 == true)
        {
            부활처리();  
        }

        if (잔기회복중 == true)
        {
            회복처리();
        }

        
        
	}

    public void 사망()//이 함수가 작동되면 플레이어가 죽은 상태인 것을 인식한다. 그 후 이 스크립트는 플레이어를 지정된 위치에 부활시키고 플레이어가 죽은 상태를 해제한다.
    {
        플레이어죽음 = true;
    }

    public void 잔기회복()
    {
        //잔기 += 1.0f;
        잔기회복중 = true;
    }

    public void 부활처리()
    {
        if (잔기 > 0)
        {
            잔기 -= 목숨감소속도;
            목숨감소 += 목숨감소속도;
            if (목숨감소 >= 1)
            {

                GameObject exist = Instantiate(player, transform.position, transform.rotation) as GameObject;//주인공을 생성한다.
                GameObject.Find("게임매니저").GetComponent<주인공정보>().총알단계초기화();
                GameObject.Find("점수매니저").GetComponent<점수매니저>().사망();
                //잔기--;
                플레이어죽음 = false;


            }
        }
    }

    public void 게임오버처리()
    {
        if (페이드아웃횟수 == 1)
        {
            GameObject exist = Instantiate(페이드아웃처리, transform.position, transform.rotation) as GameObject;
            페이드아웃횟수--;
        }

        부활시간1 += Time.deltaTime;
        if (부활시간1 >= 게임오버시간)
        {
            Application.LoadLevel("DeadScene");//데드씬으로 이동
        }
    }

    public void 회복처리()
    {
        잔기 += 목숨감소속도;
        목숨증가 += 목숨감소속도;
        if (목숨증가 >= 1)
        {
            잔기회복중 = false;//잔기회복을 끝낸다.
        }
    }

}
