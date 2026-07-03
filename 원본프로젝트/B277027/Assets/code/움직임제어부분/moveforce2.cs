using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class moveforce2 : MonoBehaviour {

    //관성,가속도있는 움직임을 처리하기 위해 만든 코드입니다.
    //대신 일정 시간 이상 움직이면 멈춥니다.

    public float xspeed;//기본속도
    public float yspeed;

    public float moveforceX;//가속도
    public float moveforceY;

    public float 타이머;
    private float 타이머2;

    private float 카메라진행속도; 

    // Use this for initialization
    void Start()
    {

        타이머2 = 0.0f;
        카메라진행속도 = GameObject.Find("Main Camera").GetComponent<카메라무브>().진행속도;

    }

    // Update is called once per frame
    void Update()
    {

        if (타이머2 < 타이머)//타이머2가 지정된 타이머시간에 도달하지 않았을 경우 계속 움직인다.
        {
            타이머2 += Time.deltaTime;

            this.transform.Translate(new Vector3(xspeed, -yspeed, 0.0f * Time.deltaTime));

            xspeed += moveforceX;
            yspeed += moveforceY;

            //GetComponent<Rigidbody2D> ().AddForce (Vector2.right * moveforceX);
            //GetComponent<Rigidbody2D> ().AddForce (Vector2.down * moveforceY);
        }

        if (타이머2 >= 타이머)
        {
            this.transform.Translate(new Vector3(0.0f, 카메라진행속도, 0.0f * Time.deltaTime));
        }

    }
}