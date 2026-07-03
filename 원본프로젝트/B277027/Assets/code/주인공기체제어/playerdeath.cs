using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playerdeath : MonoBehaviour {

    //무적시간을 포함했습니다

    public float 무적설정시간;
    private float 타이머;

    public GameObject 폭발효과;

	// Use this for initialization
	void Start () {

        타이머 = 0.0f;
		
	}
	
	// Update is called once per frame
	void Update () {

        if( 타이머 <= 무적설정시간)
        {

            타이머 += Time.deltaTime;

        }
        


		
	}

    //사망처리

    void OnCollisionEnter2D(Collision2D col)//총알이 벽이나 적에게 부딪쳤을 시 발생하는 함수.
    {

        if (타이머 >= 무적설정시간)//무적 설정 시간까지는 무적이라 총알 맞아도 죽지 않는다.
        {
            if (col.gameObject.tag == "enemybullet")
            {
                Destroy(this.gameObject);//주인공 기체 삭제.
                GameObject exist = Instantiate(폭발효과, transform.position, transform.rotation) as GameObject;
                GameObject.Find("사운드매니저1").GetComponent<효과음재생>().재생3();
                GameObject.Find("플레이어부활위치").GetComponent<player부활>().사망();
            }
        }
    }

    public void 무적온()
    {
        타이머 = 0.0f;
        //무적연출 ㄱㄱ
    }

}
