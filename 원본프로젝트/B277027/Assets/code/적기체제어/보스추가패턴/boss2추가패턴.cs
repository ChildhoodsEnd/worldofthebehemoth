using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class boss2추가패턴 : MonoBehaviour {

    //적 총알 제네레이터(생성기) 입니다.
    //총알 gatsu개를 gangyuk초 간격으로 hitsu번 쏘고 다 쏘면 jinhang1초 쉬는 총알 생성기입니다.

    //2탄 보스의 추가 패턴 입니다.

    public int gatsu;// 생성하는 총알 갯수 x
    public float gangyuk;//y 초 간격.
    public int hitsu;//최대 몇번 쏠건지 결정
    public float jinhang1;//진행한 시간

    public GameObject ebullet;//사용 할 적 총알 종류

    private float balsa = 0.0f;//진행하는 시간
    private int hitsu1;//지금까지 쏜 횟수
    private float jinhang2;//진행한 시간 0부터

    public float 설정체력;
    private float 현재체력;

    // Use this for initialization
    void Start()
    {
        // private 변수들을 시작부터 초기화
        balsa = 0.0f;
        jinhang2 = 0.0f;
        hitsu1 = 0;

        현재체력 = GameObject.Find("boss2(Clone)").GetComponent<enemymove>().enmHP;

    }

    // Update is called once per frame
    void Update()
    {
        현재체력 = GameObject.Find("boss2(Clone)").GetComponent<enemymove>().enmHP;
        if (현재체력 <= 설정체력)//설정체력 이하로 낮아지면 패턴발동
        {
            //시간이여 흘러라
            balsa += Time.deltaTime;
            jinhang2 += Time.deltaTime;

            // 총알이 생성되는 개념
            if (hitsu1 < hitsu)
            {
                if (balsa >= gangyuk)
                { //발사 타이머가 발사 간격 초를 넘었으면,
                    for (int i = 0; i < gatsu; i++)
                    {
                        GameObject exist = Instantiate(ebullet, transform.position, transform.rotation) as GameObject; //지정한 총알 생성 발사
                    }

                    hitsu1++;//발사 한 횟수를 1 더함

                    balsa = 0.0f;//발사 타이머를 초기화

                } // 발사 최대 횟수인 public 변수 hitsu까지 다 쏘면 이제 총알이 발사 되지 않는다.
            }


            if (jinhang2 >= jinhang1)
            {
                hitsu1 = 0; //총알이 발사된 횟수를 초기화
                jinhang2 = 0.0f;//진행된 시간을 초기화
                return;
            }
            ////////////////////////////////////
        }

    }
}
