using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 화면진행재개 : MonoBehaviour {

    public void 진행재개()
    {
        GameObject.Find("Main Camera").GetComponent<카메라무브>().게임진행상태on();
    }
}
