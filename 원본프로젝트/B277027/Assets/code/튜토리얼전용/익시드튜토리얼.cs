using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 익시드튜토리얼 : MonoBehaviour {

    public GameObject 클리어대화창;
    private bool 튜토리얼온;
    private float 익시드게이지;

    // Use this for initialization
    void Start () {
        튜토리얼온 = false;
	}
	
	// Update is called once per frame
	void Update () {
		
        if(튜토리얼온 == true)
        {
            익시드게이지 = GameObject.Find("player").GetComponent<exceedChange>().exceedmin;

            if (익시드게이지 <= 100)
            {
                Destroy(this.gameObject);
                GameObject exist = Instantiate(클리어대화창, transform.position, transform.rotation) as GameObject;
            }
        }

	}

    public void 튜토리얼시작()
    {
        튜토리얼온 = true;
    }

}
