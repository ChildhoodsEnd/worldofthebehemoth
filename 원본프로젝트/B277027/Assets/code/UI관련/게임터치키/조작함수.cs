using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 조작함수 : MonoBehaviour {

    private bool 만기상태;

    // Use this for initialization
    void Start() {
        만기상태 = GameObject.Find("게임매니저").GetComponent<주인공정보>().만기;
    }

    // Update is called once per frame
    void Update() {
        만기상태 = GameObject.Find("게임매니저").GetComponent<주인공정보>().만기;
    }

    public void 익시드()
    {
        if (만기상태 == true)
        {
            GameObject.Find("player").GetComponent<exceedChange>().익시드버스트발동();
        }
        if (만기상태 == false)
        {
            GameObject.Find("player(Clone)").GetComponent<exceedChange>().익시드버스트발동();
        }
    }


}
