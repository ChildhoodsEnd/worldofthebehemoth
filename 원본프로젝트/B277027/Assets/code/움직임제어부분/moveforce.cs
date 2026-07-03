using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class moveforce : MonoBehaviour {

	//관성,가속도있는 움직임을 처리하기 위해 만든 코드입니다.

	public float xspeed;//기본속도
	public float yspeed;

	public float moveforceX;//가속도
	public float moveforceY;
	
	// Update is called once per frame
	void Update () {

		this.transform.Translate(new Vector3( xspeed , -yspeed , 0.0f));

		xspeed += moveforceX;
		yspeed += moveforceY;
		
		//GetComponent<Rigidbody2D> ().AddForce (Vector2.right * moveforceX);
		//GetComponent<Rigidbody2D> ().AddForce (Vector2.down * moveforceY);
		
	}
}
