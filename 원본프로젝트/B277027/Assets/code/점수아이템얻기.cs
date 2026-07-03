using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 점수아이템얻기 : MonoBehaviour {

    void OnCollisionEnter2D(Collision2D col)//주인공이 아이템을 먹었을때
    {
        if (col.gameObject.tag == "Player")
        {
            GameObject.Find("게임매니저").GetComponent<주인공정보>().점수얻기1();
            GameObject.Find("사운드매니저1").GetComponent<효과음재생>().재생5();
            GameObject.Find("점수매니저").GetComponent<점수매니저>().아이템();
            Destroy(this.gameObject);
        }
    }

}
