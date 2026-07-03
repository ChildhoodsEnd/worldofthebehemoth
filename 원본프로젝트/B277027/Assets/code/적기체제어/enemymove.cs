using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemymove : MonoBehaviour {

    //1스테이지 보스의 움직임입니다.

	public float exspeed;
	public float eyspeed;

	public float enmHP;

	private float movetimer = 0.0f;
	private float exspeed2;
    public float damage1;
    public float damage2;

    public GameObject 보스폭발;

    //private playermove1 Script;


    // Use this for initialization
    void Start () {

		movetimer = 0.0f;
		exspeed2 = exspeed + exspeed;

        //damage1 = Script.pdamage;
        damage1 = GameObject.Find("게임매니저").GetComponent<주인공정보>().기본데미지;
        damage2 = GameObject.Find("게임매니저").GetComponent<주인공정보>().익시드데미지;


    }
	
	// Update is called once per frame
	void Update () {

		movetimer += Time.deltaTime;

		// 시간이 흐를수록 움직임의 처리 
		if (movetimer < 1.0f) {
			this.transform.Translate (new Vector3 (-exspeed, -eyspeed, 0.0f * Time.deltaTime));
		}

		//if (1.0f < movetimer && movetimer < 2.0f) {
		//	this.transform.Translate (new Vector3 (0.0f, 0.0f, 0.0f * Time.deltaTime));
		//}

		if (2.0f < movetimer && movetimer < 3.0f) {
			this.transform.Translate (new Vector3 (exspeed2, 0.0f, 0.0f * Time.deltaTime));
		}

		//if (3.0f < movetimer && movetimer < 4.0f) {
		//	this.transform.Translate (new Vector3 (0.0f, 0.0f, 0.0f * Time.deltaTime));
		//}

		if (4.0f < movetimer && movetimer < 5.0f) {
			this.transform.Translate (new Vector3 (-exspeed, +eyspeed, 0.0f * Time.deltaTime));
		}

		if (movetimer >= 6.0f) {
			movetimer = 0.0f;
			return;
		}
		///////////////////////////////////
		/// 몇번 움직일 것인지. 3번 움직인다면 3번 정확하게 돌려서 움직이게 바꾼다.

		if (enmHP <= 0.0f) {

            
            GameObject.Find("보스격파").GetComponent<스테이지클리어>().보스격파();//보스클리어이벤트
            Destroy(this.gameObject);// 적 체력이 0 이하가 되면 파괴된다.
            GameObject exist = Instantiate(보스폭발, transform.position, transform.rotation) as GameObject;//보스폭발씬을 불러온다.

        }
	}

    void OnCollisionEnter2D(Collision2D col)//총알이 벽이나 적에게 부딪쳤을 시 발생하는 함수.
    {


        if (col.gameObject.tag == "mybullet")
        {
            enmHP -= damage1;
        }

        if (col.gameObject.tag == "playerexceed")
        {
            enmHP -= damage2;
        }
    }
}
