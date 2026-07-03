using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 옆으로빠지면서사라짐 : MonoBehaviour {

    public float 빠지기설정시간;
    public float 없어지는시간;
    private float 타이머1;
    private float 타이머2;

    public float xspeed;
    public float yspeed;

	// Use this for initialization
	void Start () {

        타이머1 = 0.0f;
        타이머2 = 0.0f;
		
	}
	
	// Update is called once per frame
	void Update () {

        타이머1 += Time.deltaTime;
        if(타이머1 >= 빠지기설정시간)
        {
            타이머2 += Time.deltaTime;
            this.transform.Translate(new Vector3( xspeed , yspeed, 0.0f));
            if(타이머2 >= 없어지는시간)
            {
                Destroy(this.gameObject);//사라진다.
            }

        }
		
	}
}
