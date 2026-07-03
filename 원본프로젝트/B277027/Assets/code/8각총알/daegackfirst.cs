using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class daegackfirst : MonoBehaviour {

	//적 기체가 쏘는 총탄 제 2번입니다.
	//직선방향 총알이고 1, 9번 대각선으로 나갑니다.

	public float ebspeed;//총알 스피드
	public float time;//총알이 화면에 남아있는 시간

	// Use this for initialization
	void Start () {

		Destroy(this.gameObject, time);

	}

	// Update is called once per frame
	void Update () {

		this.transform.Translate(new Vector3( -ebspeed, -ebspeed, 0.0f));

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