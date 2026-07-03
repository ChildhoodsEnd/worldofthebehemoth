using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 익시드회복아이템 : MonoBehaviour {

    private bool 만기상태;

    // Use this for initialization
    void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {

        만기상태 = GameObject.Find("게임매니저").GetComponent<주인공정보>().만기;

    }

    void OnCollisionEnter2D(Collision2D col)//주인공이 아이템을 먹었을때
    {
        if (col.gameObject.tag == "Player")
        {

            if (만기상태 == true)
            {
                GameObject.Find("player").GetComponent<exceedChange>().아이템회복();
            }

            if (만기상태 == false)
            {
                GameObject.Find("player(Clone)").GetComponent<exceedChange>().아이템회복();
            }

            GameObject.Find("사운드매니저1").GetComponent<효과음재생>().재생5();
            GameObject.Find("점수매니저").GetComponent<점수매니저>().아이템();
            Destroy(this.gameObject);
        }
    }

}
