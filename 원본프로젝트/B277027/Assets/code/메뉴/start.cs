using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class start : MonoBehaviour {

    public GameObject 스테이지셀렉트메뉴;
    public GameObject 인포메이션창;

    public void 게임시작()
    {
        GameObject.Find("효과음").GetComponent<효과음재생>().재생1();
        //GameObject.Find("페이드아웃불러오기").GetComponent<페이드아웃하기>().페이드아웃효과();
        Application.LoadLevel("shooting battle part1");
        
        //GameObject exist = Instantiate(페이드아웃, transform.position, transform.rotation) as GameObject;
        
    }

    public void 종료()
    {
        GameObject.Find("효과음").GetComponent<효과음재생>().재생1();
        Application.Quit();
    }

    public void 타이틀로()
    {
        GameObject.Find("효과음").GetComponent<효과음재생>().재생1();
        Application.LoadLevel("title");
    }

    public void 게임시작2()
    {
        GameObject.Find("효과음").GetComponent<효과음재생>().재생1();
        Application.LoadLevel("shooting battle part2");
    }

    public void 게임시작3()
    {
        GameObject.Find("효과음").GetComponent<효과음재생>().재생1();
        Application.LoadLevel("shooting battle part3");
    }

    public void 프롤로그()
    {
        GameObject.Find("효과음").GetComponent<효과음재생>().재생1();
        Application.LoadLevel("prolog");
    }

    public void 스테이지셀렉트()
    {
        GameObject.Find("효과음").GetComponent<효과음재생>().재생1();
        GameObject exist = Instantiate(스테이지셀렉트메뉴, transform.position, transform.rotation) as GameObject;
    }

    public void 되돌아가기()
    {
        GameObject.Find("효과음").GetComponent<효과음재생>().재생1();
        GameObject.Find("스테이지셀렉트(Clone)").GetComponent<현재BGM삭제>().삭제();
    }

    public void 개발자되돌아가기()
    {
        GameObject.Find("효과음").GetComponent<효과음재생>().재생1();
        GameObject.Find("개발자인포메이션(Clone)").GetComponent<현재BGM삭제>().삭제();
    }

    public void 리게임()
    {
        int 스테이지 = 주인공정보.현재스테이지저장;

        if(스테이지 == 1)
        {
            게임시작();
        }

        if (스테이지 == 2)
        {
            게임시작2();
        }

        if (스테이지 == 3)
        {
            게임시작3();
        }
        
    }

    public void 인포메이션()
    {
        GameObject.Find("효과음").GetComponent<효과음재생>().재생1();
        GameObject exist = Instantiate(인포메이션창, transform.position, transform.rotation) as GameObject;
    }

}


