using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemyG2 : MonoBehaviour {

    //잡몹들을 스폰하는 코드입니다.
    //일정시간 지난 후 작동합니다.

    private int gatsu;// 한번에 나오는 적의 수

    public float gangyuk;//y 초 간격.
    public int hitsu;//최대 생성되는 적의 갯수
    public float jinhang1;//진행한 시간
    public bool 생성하고없어지는가;//체크하지않으면 이 적 생성 오브젝트는 사라지지 않는다.
    public float 대기설정시간;

    public GameObject enemy;//사용 할 적 총알 종류

    private float balsa = 0.0f;//진행하는 시간
    private float 대기시간 = 0.0f;//작동하기 위해 대기하는 시간.
    private int hitsu1;//지금까지 쏜 횟수
    private float jinhang2;//진행한 시간 0부터

    public bool 스위치 = false;//true가 되면 작동한다.


    // Use this for initialization
    void Start()
    {
        // private 변수들을 시작부터 초기화
        balsa = 0.0f;
        jinhang2 = 0.0f;
        hitsu1 = 0;

        gatsu = 1;

        대기시간 = 0.0f; 

    }

    // Update is called once per frame
    void Update()
    {
        //시간이여 흘러라
        if (스위치 == true)// 스위치 온 함수가 발동하고 나서부터 발동한다.
        {

            대기시간 += Time.deltaTime;

            if (대기시간 >= 대기설정시간)//대기 설정시간 이상 되야 발동한다.
            {
                balsa += Time.deltaTime;
                jinhang2 += Time.deltaTime;


                // 총알이 생성되는 개념
                if (hitsu1 < hitsu)
                {
                    if (balsa >= gangyuk)
                    { //발사 타이머가 발사 간격 초를 넘었으면,
                        for (int i = 0; i < gatsu; i++)
                        {
                            GameObject exist = Instantiate(enemy, transform.position, transform.rotation) as GameObject; //지정한 적생성
                        }

                        hitsu1++;//발사 한 횟수를 1 더함

                        balsa = 0.0f;//발사 타이머를 초기화

                    } // 발사 최대 횟수인 public 변수 hitsu까지 다 쏘면 이제 총알이 발사 되지 않는다.

                }


                if (jinhang2 >= jinhang1)
                {

                    if (생성하고없어지는가 == true)
                    {
                        Destroy(this.gameObject);//이 제네레이터를 삭제.
                    }


                    hitsu1 = 0; //총알이 발사된 횟수를 초기화
                    jinhang2 = 0.0f;//진행된 시간을 초기화
                    return;
                }
            }
        }
        ////////////////////////////////////

    }

    public void 스위치온()//다른 곳에서 받아와 사용할 수 있는 스위치를 켤 수 있는 퍼블릭 함수.
    {
        스위치 = true;
        GetComponent<BoxCollider2D>().enabled = false;
    }

    void OnCollisionEnter2D(Collision2D col)//메인카메라에 종속되어있는 스위치 컬라이더에 부딫쳤을 시 발동.
    {
        if (col.gameObject.tag == "switch")
        {
            스위치온();
        }
    }


}
