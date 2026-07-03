using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 이동하기 : MonoBehaviour {

    public GameObject 클리어대화창;

    
    void OnCollisionEnter2D(Collision2D col)//주인공과 접촉
    {
        Debug.Log("접촉");

        if (col.gameObject.tag == "Player")
        {
            Destroy(this.gameObject);
            GameObject.Find("사운드매니저1").GetComponent<효과음재생>().재생5();
            GameObject exist = Instantiate(클리어대화창, transform.position, transform.rotation) as GameObject;
        }

    }

}
