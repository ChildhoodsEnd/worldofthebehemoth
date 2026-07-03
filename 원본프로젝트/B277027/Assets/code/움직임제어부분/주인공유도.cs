using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 주인공유도 : MonoBehaviour {

    private Transform target;//타겟인 주인공
    private Vector3 direction;//거리
    public float velocity;//접근속도

    public float 지정타이머;//이 시간이 되면 정지한다.
    private float 타이머;

    private bool 만기상태;

    // Use this for initialization
    void Start () {

        타이머 = 0.0f;
        만기상태 = GameObject.Find("게임매니저").GetComponent<주인공정보>().만기;

    }
	
	// Update is called once per frame
	void Update () {

        만기상태 = GameObject.Find("게임매니저").GetComponent<주인공정보>().만기;
       
        타겟팅();//주인공 혹은 주인공클론 기체를 타겟팅한다.

        행동();
        
    }

    public void 타겟팅()
    {

        if (만기상태 == true)
        {
            var player = GameObject.Find("player");

            if (player != null)
            { 
                target = player.transform;
            }
            
        }
        if (만기상태 == false)
        {
            var player = GameObject.Find("player(Clone)");

            if (player != null)//플레이어가 널 이 아닐시
            {
                target = player.transform;
            }
        }

    }

    public void 행동()
    {
        if (타이머 <= 지정타이머)//지정타이머에 도달하면 멈춘다.
        {

            if (target != null)//타겟이 널이 아닌 활성화가 되어있을 때만 작동.
            {

                타이머 += Time.deltaTime;//지정타이머가 흐른다.

                direction = (target.position - transform.position).normalized;

                // 이 기체와 주인공간의 거리를 구한다.
                float distance = Vector3.Distance(target.position, transform.position);

                this.transform.position = new Vector3(transform.position.x + (direction.x * velocity),
                                                           transform.position.y + (direction.y * velocity),
                                                             transform.position.z + (direction.z * velocity));
            }

        }
    }

}
