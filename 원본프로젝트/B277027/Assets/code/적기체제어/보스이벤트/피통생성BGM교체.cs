using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 피통생성BGM교체 : MonoBehaviour {

    public GameObject 보스피통UI;

    // Use this for initialization
    void Start () {

        //GameObject.Find("스테이지BGM").GetComponent<현재BGM삭제>().삭제();
        GameObject exist = Instantiate (보스피통UI, transform.position, transform.rotation) as GameObject;

    }
	
	// Update is called once per frame
	void Update () {
		
	}
}
// 현재 스테이지 BGM을 삭제하는 함수 기능은 워닝 스크립트로 이전.
