using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemyshot2 : MonoBehaviour {

    //적 기체가 쏘는 총탄 제 2번입니다.
    //직선방향 총알인데 랜덤 각도로 나갑니다.
    //1번과 다른 이유는 y축으로 날아가는 총알이 아니고 x축 총알입니다.

    public float ebspeed;//총알 스피드
    public float gakdo;//각도 범위
    public float time;//총알이 화면에 남아있는 시간

    private float ebrandom;

    // Use this for initialization
    void Start()
    {

        ebrandom = Random.Range(-gakdo, gakdo);// 생성될때 각도가 결정된다.

        Destroy(this.gameObject, time);

    }

    // Update is called once per frame
    void Update()
    {

        this.transform.Translate(new Vector3(ebspeed, ebrandom, 0.0f ));

    }

    void OnCollisionEnter2D(Collision2D col)//총알이 벽이나 적에게 부딪쳤을 시 발생하는 함수.
    {
        if (col.gameObject.tag == "Player")
        {
            Destroy(this.gameObject);//이 총알 오브젝트를 삭제.
        }
        if (col.gameObject.tag == "playerexceed")
        {
            Destroy(this.gameObject);//이 총알 오브젝트를 삭제.
        }
    }
   
}
