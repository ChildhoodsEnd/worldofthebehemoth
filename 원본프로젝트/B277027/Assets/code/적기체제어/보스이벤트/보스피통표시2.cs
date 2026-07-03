using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class 보스피통표시2 : MonoBehaviour {

    public Slider 보스피통;
    public float 시작시피차는속도;
    private float 시작설정피통;
    private float 시작피통1;
    private float 최대피통;

    private bool 다찼다;

    private bool 보스격파;

    // Use this for initialization
    void Start()
    {

        다찼다 = false;
        보스격파 = false;
        시작설정피통 = GameObject.Find("boss2(Clone)").GetComponent<enemymove>().enmHP;
        시작피통1 = 0.0f;
        최대피통 = GameObject.Find("boss2(Clone)").GetComponent<enemymove>().enmHP;

        보스피통.maxValue = 최대피통;
        보스피통.value = 시작피통1;


    }

    // Update is called once per frame
    void Update()
    {

        보스피통.maxValue = 최대피통;
        시작설정피통 = GameObject.Find("boss2(Clone)").GetComponent<enemymove>().enmHP;

        보스격파 = GameObject.Find("보스격파").GetComponent<스테이지클리어>().클리어;

        if (보스격파 == true)
        {
            Destroy(this.gameObject);
        }

        if (다찼다 == false)
        {
            시작피통1 += 시작시피차는속도;
            보스피통.value = 시작피통1;
            if (시작피통1 >= 시작설정피통)
            {
                다찼다 = true;
            }

        }

        if (다찼다 == true)
        {
            보스피통.value = GameObject.Find("boss2(Clone)").GetComponent<enemymove>().enmHP;
        }



    }
}

