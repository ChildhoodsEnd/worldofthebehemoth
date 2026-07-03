using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class exceedChange : MonoBehaviour {

    //익시드차지 관련입니다.
    //playermove1 과 분리했습니다.
    //스사노오는 space 키로 공격을 하여 기체의 익시드게이지를 채운 후, 익시드 게이지가 가득 차게 되면 필살기인 "익시드 버스트"를 x키로 사용 가능합니다.

    //조작함수 : 익시드차지();  , 익시드버스트발동();

    public float exceedmin;
    public float exceedmax;// exceed min이 max수치와 같아질 경우 익시드 버스터를 사용할 수 있습니다.
    public GameObject 익시드버스트;

    private bool 만기상태;

    public float 회복수치;

    // Use this for initialization
    void Start () {

        exceedmax = GameObject.Find("게임매니저").GetComponent<주인공정보>().최대익시드게이지;
        exceedmin = GameObject.Find("게임매니저").GetComponent<주인공정보>().저장익시드게이지;

        만기상태 = GameObject.Find("게임매니저").GetComponent<주인공정보>().만기;

    }
	
	// Update is called once per frame
	void Update () {

        만기상태 = GameObject.Find("게임매니저").GetComponent<주인공정보>().만기;

        ///////////////////////////////////////////////////////// 공격버튼 조작

        if (Input.GetKey(KeyCode.Space))//만일 스페이스 바 키가 눌린다면;
        {

            익시드차지();

        }
        if (Input.GetKey(KeyCode.X))//만일 X 키가 눌린다면;
        {

            익시드버스트발동();

        }

    }

    public void 아이템회복()
    {
        exceedmin += 회복수치;
    }

    public void 익시드버스트발동()
    {
        if (exceedmax <= exceedmin)//만일 익시드 게이지가 가득 찼다면
        {

            GameObject exist = Instantiate(익시드버스트, transform.position, transform.rotation) as GameObject;
            Debug.Log("익시드 버스트 발동");

            if (만기상태 == true)
            {
                var player = GameObject.Find("player");
                if (player != null)
                {
                    player.GetComponent<playerdeath>().무적온();
                }
            }
            if (만기상태 == false)
            {
                var player = GameObject.Find("player(Clone)");
                if (player != null)
                {
                    player.GetComponent<playerdeath>().무적온();
                }
            }

            exceedmin = 0;

        }
        else
        {
            Debug.Log(exceedmin);
        }
    }

    public void 익시드차지()
    {
        if (exceedmin <= exceedmax)//만일 익시드게이지가 맥스게이지보다 작다면
        {
            exceedmin++;//익시드게이지가 증가합니다.
        }

        if (exceedmin >= exceedmax)
        {
            exceedmin = exceedmax;
        }
    }

}
