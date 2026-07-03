using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playershot : MonoBehaviour {
    //스사노오의 Gun 부분을 제어하는 스크립트입니다.
    //조작함수 : 총알발사함수();

    public GameObject bullet;//사용 할 총알
    public GameObject bullet2;//사용 할 총알
    public GameObject bullet3;//사용 할 총알
    public int 최대총알갯수;

    private int 현재총알갯수;
    private int 총알단계;

	// Use this for initialization
	void Start () {

        최대총알갯수 = GameObject.Find("게임매니저").GetComponent<주인공정보>().최대총알갯수설정;
        총알단계 = GameObject.Find("게임매니저").GetComponent<주인공정보>().총알레벨;
        현재총알갯수 = 0;
		
	}
	
	// Update is called once per frame
	void Update () {

        if (Input.GetKey(KeyCode.Space))//만일 스페이스 바 키가 눌린다면;
        {
            총알발사함수();
        }

        총알단계 = GameObject.Find("게임매니저").GetComponent<주인공정보>().총알레벨;

    }

    public void 총알갯수감소()
    {
        현재총알갯수--;
    }

    public void 총알발사함수()
    {
        if (최대총알갯수 > 현재총알갯수)
        {
            if (총알단계 == 1)
            {
                GameObject exist = Instantiate(bullet, transform.position, transform.rotation) as GameObject;
            }
            if (총알단계 == 2)
            {
                GameObject exist = Instantiate(bullet2, transform.position, transform.rotation) as GameObject;
            }
            if (총알단계 == 3)
            {
                GameObject exist = Instantiate(bullet3, transform.position, transform.rotation) as GameObject;
            }

            //현재총알갯수++;

        }
    }

}
