using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 카메라쫓아가기 : MonoBehaviour {

    private float speed;

	// Update is called once per frame
	void Update () {


        speed = GameObject.Find("Main Camera").GetComponent<카메라무브>().진행속도2;

        this.transform.Translate(new Vector3(0.0f, speed, 0.0f * Time.deltaTime));

    }
}
