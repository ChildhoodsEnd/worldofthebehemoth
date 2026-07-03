using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 페이드아웃하기 : MonoBehaviour {

    public GameObject 페이드아웃이펙트;

    public void 페이드아웃효과()
    {
        GameObject exist = Instantiate(페이드아웃이펙트, transform.position, transform.rotation) as GameObject;
    }

}
