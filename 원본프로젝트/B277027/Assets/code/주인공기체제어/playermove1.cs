using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//1호기체 스사노오의 조작 스크립트코드입니다. 스사노오는 space 키로 공격을 하여 기체의 익시드게이지를 채운 후, 익시드 게이지가 가득 차게 되면 필살기인 "익시드 버스트"를 x키로 사용 가능합니다.
//움직임 스크립트입니다.

public class playermove1 : MonoBehaviour
{

    // Use this for initialization

    //조작함수 : 상();, 하();, 좌();, 우();


    //Public 변수 설정. public으로 설정해 둠으로서 유니티 프로그램 자체에서 속도 수치를 바꿀 수 있도록 만들었습니다. 
    public float xspeed;//좌 우로 움직이는 속도
    public float yspeed;//상 하로 움직이는 속도

	public float pdamage;//기본 총알 데미지

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {



        //////////////////////////////////////////////////////// 이동버튼 조작

        if (Input.GetKey(KeyCode.UpArrow))//만일 위쪽 화살표 십자키가 눌린다면;
        {
            상();
        }

        if (Input.GetKey(KeyCode.DownArrow))//만일 아래쪽 화살표 십자키가 눌린다면;
        {
            하();
        }


        if (Input.GetKey(KeyCode.LeftArrow))//만일 왼쪽화살표 십자키가 눌린다면;
        {
            좌();
        }

        if (Input.GetKey(KeyCode.RightArrow))//만일 오른쪽화살표 십자키가 눌린다면;
        {
            우();
        }
        
       


    }

    public void 상()
    {
        this.transform.Translate(new Vector3(0.0f, yspeed, 0.0f * Time.deltaTime));
        // 위쪽으로 퍼블릭 변수 yspeed 만큼의 속도로 이동.
       
    }

    public void 하()
    {
        this.transform.Translate(new Vector3(0.0f, -yspeed, 0.0f * Time.deltaTime));
        // 아래쪽으로 퍼블릭 변수 yspeed 만큼의 속도로 이동.
       
    }

    public void 좌()
    {
        this.transform.Translate(new Vector3(-xspeed, 0.0f, 0.0f * Time.deltaTime));
        // 왼쪽으로 퍼블릭 변수 xspeed 만큼의 속도로 이동.
        
    }

    public void 우()
    {
        this.transform.Translate(new Vector3(xspeed, 0.0f, 0.0f * Time.deltaTime));
        // 오른쪽으로 퍼블릭 변수 xspeed 만큼의 속도로 이동.
        
    }


}

