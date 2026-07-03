using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 스테이지3중보 : MonoBehaviour {

    public float enmHP;
    public float damage1;
    public float damage2;
    
    public GameObject 드랍템;
    public GameObject 폭발효과1;

    public GameObject 중보피통;

    // Use this for initialization
    void Start()
    {

        GameObject.Find("Main Camera").GetComponent<카메라무브>().게임진행상태off();

        damage1 = GameObject.Find("게임매니저").GetComponent<주인공정보>().기본데미지;
        damage2 = GameObject.Find("게임매니저").GetComponent<주인공정보>().익시드데미지;

        GameObject exist = Instantiate(중보피통, transform.position, transform.rotation) as GameObject;

    }

    // Update is called once per frame
    void Update()
    {

        if (enmHP <= 0.0f)
        {
            GameObject.Find("게임매니저").GetComponent<주인공정보>().적죽여서점수얻기1();
            Destroy(this.gameObject);// 적 체력이 0 이하가 되면 파괴된다.
            GameObject.Find("점수매니저").GetComponent<점수매니저>().적격추();
            GameObject.Find("보스격파").GetComponent<스테이지클리어>().중보격파();
            GameObject exist1 = Instantiate(폭발효과1, transform.position, transform.rotation) as GameObject;
            GameObject exist = Instantiate(드랍템, transform.position, transform.rotation) as GameObject;
            GameObject.Find("Main Camera").GetComponent<카메라무브>().게임진행상태on();

        }

    }


    void OnCollisionEnter2D(Collision2D col)//총알이 벽이나 적에게 부딪쳤을 시 발생하는 함수.
    {
        if (col.gameObject.tag == "mybullet")
        {
            enmHP -= damage1;
        }

        if (col.gameObject.tag == "playerexceed")
        {
            enmHP -= damage2;
        }
    }
}
