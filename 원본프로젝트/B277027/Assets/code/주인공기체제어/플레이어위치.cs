using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 플레이어위치 : MonoBehaviour {

    public Vector3 pos;
    public float 지금x;
    public float 지금y;
    public float 지금z;

	
	// Update is called once per frame
	void Update () {

        pos = this.gameObject.transform.position;

        지금x = pos.x;
        지금y = pos.y;
        지금z = pos.z;

		
	}
}
