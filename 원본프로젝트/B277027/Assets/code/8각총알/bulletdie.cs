using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bulletdie : MonoBehaviour {

	//원래 없는 빈 게임오브젝트를 없애는 코드입니다.

	public float time;//이 오브젝트가 화면에 남아있는 시간

	// Use this for initialization
	void Start () {
		Destroy(this.gameObject, time);//오브젝트를 없앤다.
	}
	
}
