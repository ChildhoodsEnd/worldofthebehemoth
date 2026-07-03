using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 페이드아웃 : MonoBehaviour {
    public UnityEngine.UI.Image 페이드;

    public float 페이드수준;
    //public float 설정타이머;
    public float 페이드속도;
    //private float 타이머;

    public bool 페이드아웃됬다;

    // Use this for initialization
    void Start()
    {

        페이드수준 = 0.0f;
        //타이머 = 0.0f;

        페이드아웃됬다 = false;

    }

    // Update is called once per frame
    void Update()
    {

        // 타이머 += Time.deltaTime;
        if (페이드아웃됬다 == false)
        {
            if (페이드수준 <= 1.0f)
            {
                페이드수준 += 페이드속도;
                페이드.color = new Color(0, 0, 0, 페이드수준);
            }

            if (페이드수준 >= 1.0f)
            {
                페이드아웃됬다 = true;
                //Destroy(this.gameObject);
            }
        }

    }
}