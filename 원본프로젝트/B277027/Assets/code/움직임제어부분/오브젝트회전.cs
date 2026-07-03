using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 오브젝트회전 : MonoBehaviour {

    public float 회전속도;
	
	// Update is called once per frame
	void Update () {

        this.transform.Rotate(new Vector3(0.0f, 0.0f, 회전속도), Space.Self);

    }
}
