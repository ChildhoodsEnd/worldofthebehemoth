using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 보스폭발이벤트1 : MonoBehaviour {

    //게임 클리어 시 주인공이 무적이 됩니다.

    private bool 만기상태;

    // Use this for initialization
    void Start () {

        만기상태 = GameObject.Find("게임매니저").GetComponent<주인공정보>().만기;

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
            if (player != null)//플레이어가 널 이 아닐시
            {
                player.GetComponent<playerdeath>().무적온();
            }
        }


    }
	
	
}
