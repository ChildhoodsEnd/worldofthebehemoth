using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 다음스테이지로 : MonoBehaviour {

    public void 타이틀로()
    {
        //GameObject.Find("클리어메뉴효과음").GetComponent<효과음재생>().재생1();
        Application.LoadLevel("title");
    }

    public void 스테이지2()
    {
        GameObject.Find("게임매니저").GetComponent<주인공정보>().연속스테이지온();
        GameObject.Find("점수매니저").GetComponent<점수매니저>().얻은점수가져가기();
        //GameObject.Find("클리어메뉴효과음").GetComponent<효과음재생>().재생1();
        Application.LoadLevel("shooting battle part2");
    }

    public void 스테이지3()
    {
        GameObject.Find("게임매니저").GetComponent<주인공정보>().연속스테이지온();
        GameObject.Find("점수매니저").GetComponent<점수매니저>().얻은점수가져가기();
        //GameObject.Find("클리어메뉴효과음").GetComponent<효과음재생>().재생1();
        Application.LoadLevel("shooting battle part3");

    }

    public void 종료()
    {
        //GameObject.Find("클리어메뉴효과음").GetComponent<효과음재생>().재생1();
        Application.Quit();
    }

}
