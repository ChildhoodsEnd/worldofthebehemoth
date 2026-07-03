using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 주인공정보 : MonoBehaviour {

    public float 기본잔기;
    public float 기본데미지;
    public float 익시드데미지;
    public float 얻은점수;
    public static float 얻은점수저장;
    public int 최대총알갯수설정;
    public int 총알레벨;
    public int 총알최대레벨;

    public float 주인공위치x;
    public float 주인공위치y;
    public float 주인공위치z;


    private float 최대목숨;
    private float 목숨2;
    private float 지금잔기;

    public float 현재익시드게이지;
    public float 저장익시드게이지;
    public float 최대익시드게이지;

    public bool 만기;

    public static bool 연속스테이지;

    public int 현재스테이지;
    public static int 현재스테이지저장;

    // Use this for initialization
    void Start () {

        현재스테이지저장 = 현재스테이지;//현재 스테이지가 몇 번 스테이지인지 저장. 게임 오버=>리스타트 시 관여하는 인수.

       얻은점수 = 0.0f;
       얻은점수저장 = 0.0f;
        총알레벨 = 1;
        
        if( 연속스테이지 == true)//만일 전 스테이지에서 이어서 플레이라면 발동.
        {
            얻은점수 = 점수매니저.얻은점수저장;
            총알레벨 = 점수매니저.총알레벨저장2;
            연속스테이지 = false;
        }

        최대목숨 = 기본잔기;
        목숨2 = 최대목숨 - 1;

        현재익시드게이지 = 0.0f;//폭탄 익시드 게이지 초기화
        저장익시드게이지 = 0.0f;

        만기 = true;//처음에는 활성화이다.


	}
	
	// Update is called once per frame
	void Update () {

        저장익시드게이지 = 현재익시드게이지;
        얻은점수저장 = 얻은점수;

        만기처리();

        플레이어정보처리();

    }

    public void 점수얻기1()
    {
        얻은점수 += 50;
    }

    public void 적죽여서점수얻기1()
    {
        얻은점수 += 20;
    }

    public void 연속스테이지온()
    {
        연속스테이지 = true;
    }

    public void 총알단계업()
    {
        총알레벨++;
    }

    public void 총알단계초기화()
    {
        총알레벨 = 1;
    }

    public void 플레이어정보처리()
    {
        if (만기 == true)
        {
            var player = GameObject.Find("player");
            if (player != null)
            {
                주인공위치x = player.GetComponent<플레이어위치>().지금x;
                주인공위치y = player.GetComponent<플레이어위치>().지금y;
                주인공위치z = player.GetComponent<플레이어위치>().지금z;
                현재익시드게이지 = player.GetComponent<exceedChange>().exceedmin;
            }
        }

        if (만기 == false)
        {
            var playerClone = GameObject.Find("player(Clone)");
            if (playerClone != null)
            {
                주인공위치x = playerClone.GetComponent<플레이어위치>().지금x;
                주인공위치y = playerClone.GetComponent<플레이어위치>().지금y;
                주인공위치z = playerClone.GetComponent<플레이어위치>().지금z;
                현재익시드게이지 = playerClone.GetComponent<exceedChange>().exceedmin;
            }
        }

        if (총알레벨 > 총알최대레벨)
        {
            총알레벨 = 총알최대레벨;
        }

    }

    public void 만기처리()
    {
        지금잔기 = GameObject.Find("플레이어부활위치").GetComponent<player부활>().잔기;

        if (지금잔기 < 최대목숨)//한번이라도 죽으면 만기 스위치가 꺼져서 주인공 클론만 인식된다.
        {
            만기 = false;
        }
    }

}
