using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 이벤트용잡몹등장 : MonoBehaviour {

    public GameObject 잡몹;
    public GameObject 클리어대화창;
    public float 이벤트시간설정;
    private float 타이머;
    private bool 이벤트온;

    public bool 대화창생성;

	// Use this for initialization
	void Start () {

        타이머 = 0.0f;
        이벤트온 = false;
		
	}
	
	// Update is called once per frame
	void Update () {

        if(이벤트온 == true)
        {
            타이머 += Time.deltaTime;
            if(타이머 >= 이벤트시간설정)
            {
                Destroy(this.gameObject);
                if (대화창생성 == true)
                {
                    GameObject exist = Instantiate(클리어대화창, transform.position, transform.rotation) as GameObject;
                }
            }
        }
		
	}

    public void 몹생성이벤트()
    {
        GameObject exist = Instantiate(잡몹, transform.position, transform.rotation) as GameObject;
        이벤트온 = true;
    }

}
