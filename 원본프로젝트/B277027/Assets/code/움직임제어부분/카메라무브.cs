using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 카메라무브 : MonoBehaviour {

    public float 진행속도;
    public bool 게임진행;

    public float 진행속도2;

	// Use this for initialization
	void Start () {

        게임진행 = true;
        진행속도2 = 진행속도;//다른 캐릭터들이 따라가는 속도
		
	}
	
	// Update is called once per frame
	void Update () {

        if (게임진행 == true)
        {
            this.transform.Translate(new Vector3(0.0f, 진행속도, 0.0f * Time.deltaTime));
            진행속도2 = 진행속도;
        }

        if (게임진행 == false)
        {
            진행속도2 = 0.0f;
        }


    }
   
    public void 게임진행상태off()
    {
        
            게임진행 = false;
       
    }

    public void 게임진행상태on()
    {
        
            게임진행 = true;

    }

}
