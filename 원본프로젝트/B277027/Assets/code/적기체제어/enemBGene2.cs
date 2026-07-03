using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemBGene2 : MonoBehaviour {

    //적 총알 제네레이터(생성기) 입니다.
    //2초동안 총알 gatsu개를 gangyuk초 간격으로 hitsu번 쏘고 다 쏘면 jinhang1초 쉬는 총알 생성기입니다.
    //1번과 분리한 이유는 이 제네레이터는 일정 시간이 지나야 작동합니다. 지연, 대기시간이 존재.
    //일반 소형 적들이 많이 사용할 코드입니다.


    public int gatsu;// 생성하는 총알 갯수 x
    public float gangyuk;//y 초 간격.
    public int hitsu;//최대 몇번 쏠건지 결정
    public float jinhang1;//진행한 시간
    public float 설정대기시간;//대기시간. 이 시간이 지나야 총알을 발사.

    public GameObject ebullet;//사용 할 적 총알 종류

    private float balsa = 0.0f;//진행하는 시간
    private int hitsu1;//지금까지 쏜 횟수
    private float jinhang2;//진행한 시간 0부터
    private float 대기시간;


    // Use this for initialization
    void Start()
    {
        // private 변수들을 시작부터 초기화
        balsa = 0.0f;
        jinhang2 = 0.0f;
        hitsu1 = 0;

        대기시간 = 0.0f;

    }

    // Update is called once per frame
    void Update()
    {

        대기시간 += Time.deltaTime;

        if (대기시간 >= 설정대기시간)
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

        }
        //////////////////////////////////////////////

    }
}
