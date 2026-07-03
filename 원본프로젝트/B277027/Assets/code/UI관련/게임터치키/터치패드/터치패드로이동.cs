using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 터치패드로이동 : MonoBehaviour {

    private joystick 조이스틱;   //조이스틱 스크립트
    public float MoveSpeed;     //플레이어 이동속도

    private Vector3 moveVector1; //플레이어 이동벡터
    private Transform transform1;

    void Start()
    {
        var 스틱 = GameObject.Find("백그라운드");
        if (스틱 != null)
        {
            조이스틱 = 스틱.GetComponent<joystick>();
        }
        transform1 = transform;      //Transform 캐싱
        moveVector1 = Vector3.zero;  //플레이어 이동벡터 초기화
    }

    void Update()
    {
        //터치패드 입력 받기
        HandleInput();
    }

    void FixedUpdate()
    {
        //플레이어 이동
        Move();
    }

    public void HandleInput()
    {
        moveVector1 = PoolInput();
    }

    public Vector3 PoolInput()
    {
        float h = 조이스틱.수평값얻기();
        float v = 조이스틱.수직값얻기();
        Vector3 moveDir = new Vector3(h, v, 0).normalized;//일반화.

        return moveDir;
    }

    public void Move()
    {
        transform1.Translate(moveVector1 * MoveSpeed);
    }
}
