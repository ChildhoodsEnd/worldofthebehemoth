using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class 하좌 : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{

    private bool 버튼누르기;
    private bool 만기상태;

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
            if (만기상태 == true)
            {
                GameObject.Find("player").GetComponent<playermove1>().하();
                GameObject.Find("player").GetComponent<playermove1>().좌();
            }
            if (만기상태 == false)
            {
                GameObject.Find("player(Clone)").GetComponent<playermove1>().하();
                GameObject.Find("player(Clone)").GetComponent<playermove1>().좌();
            }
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
}

