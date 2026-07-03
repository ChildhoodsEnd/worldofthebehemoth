using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class warning : MonoBehaviour {

    private float x;
    private float y;
    private float z;


    // Use this for initialization
    void Start () {
        GameObject.Find("스테이지BGM").GetComponent<현재BGM삭제>().삭제(); // 워닝 메세지가 나올때 현재 스테이지 BGM을 지웁니다.
    }
	
	// Update is called once per frame
	void Update () {

        {
            x = GameObject.Find("경고표시").GetComponent<플레이어위치>().지금x;
            y = GameObject.Find("경고표시").GetComponent<플레이어위치>().지금y;
            z = GameObject.Find("경고표시").GetComponent<플레이어위치>().지금z;

            this.transform.position = new Vector3(x, y, z);
        }

    }
}
