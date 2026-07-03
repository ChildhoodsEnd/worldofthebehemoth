using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class 공격 : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{

    private bool 버튼누르기;
    private bool 만기상태;

    //GameObject.Find("조작함수").GetComponent<공격>().공격키세트(); 로 불러올 수 있다.

    // Use this for initialization
    void Start()
    {

        버튼누르기 = false;
        만기상태 = GameObject.Find("게임매니저").GetComponent<주인공정보>().만기;

    }

    // Update is called once per frame
    void Update()
    {

        만기상태 = GameObject.Find("게임매니저").GetComponent<주인공정보>().만기;

        if (버튼누르기 == true)
        {

            공격키세트();
            
        }

    }

    public void OnPointerDown(PointerEventData eventData)
    {
        버튼누르기 = true;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        버튼누르기 = false;
    }

    public void 누르기()
    {
        버튼누르기 = true;
    }

    public void 떼기()
    {
        버튼누르기 = false;
    }

    public void 공격키세트()
    {
        GameObject.Find("playergun").GetComponent<playershot>().총알발사함수();

        if (만기상태 == true)
        {
            GameObject.Find("player").GetComponent<exceedChange>().익시드차지();
        }
        if (만기상태 == false)
        {
            GameObject.Find("player(Clone)").GetComponent<exceedChange>().익시드차지();
        }
    }

}

