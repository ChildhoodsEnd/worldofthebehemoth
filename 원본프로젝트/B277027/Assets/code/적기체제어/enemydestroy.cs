using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemydestroy : MonoBehaviour {

	//적 잡몹의 체력과 파괴를 담당합니다.

	public float enmHP;
	public float damage1;
    public float damage2;
    public int 드랍확률설정;

    public GameObject 골드템;

    private int 드랍확률;
    private int 폭발음설정;

    public GameObject 폭발효과1;
    public GameObject 폭발효과2;

    // Use this for initialization
    void Start () {

        damage1 = GameObject.Find("게임매니저").GetComponent<주인공정보>().기본데미지;
        damage2 = GameObject.Find("게임매니저").GetComponent<주인공정보>().익시드데미지;
        드랍확률 = Random.Range(0, 100);
        폭발음설정 = Random.Range(0, 100);

    }
	
	// Update is called once per frame
	void Update () {

		if (enmHP <= 0.0f) {
            GameObject.Find("게임매니저").GetComponent<주인공정보>().적죽여서점수얻기1();
            Destroy(this.gameObject);// 적 체력이 0 이하가 되면 파괴된다.
            GameObject.Find("점수매니저").GetComponent<점수매니저>().적격추();

            if ( 폭발음설정 <= 50)
            {
                GameObject.Find("사운드매니저1").GetComponent<효과음재생>().재생1();
                GameObject exist = Instantiate(폭발효과1, transform.position, transform.rotation) as GameObject;
            }
            else if (폭발음설정 > 50)
            {
                GameObject.Find("사운드매니저1").GetComponent<효과음재생>().재생2();
                GameObject exist = Instantiate(폭발효과2, transform.position, transform.rotation) as GameObject;
            }

            if (드랍확률 < 드랍확률설정)
            {
                GameObject exist = Instantiate(골드템, transform.position, transform.rotation) as GameObject;
            }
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
