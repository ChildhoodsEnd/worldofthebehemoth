using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class susanoo_bullet : MonoBehaviour {
    //스사노오의 총알을 컨트롤하고 조정하는 스크립트입니다.

    public float sbspeed; // 퍼블릭 변수로서 스사노오의 총알의 속도를 조정합니다
    public ParticleSystem 탄착폭발;
    public GameObject 탄착폭발2;

    private Renderer renderer1;

    // Use this for initialization
    void Start() {;
        //Destroy(transform.gameObject, 3f);
        renderer1 = GetComponent<Renderer>();
     }
	// Update is called once per frame
	void Update () {

        if (renderer1.isVisible == false)
        {
            Destroy(this.gameObject);
            
            return;
        }

        this.transform.Translate(new Vector3(0.0f, sbspeed, 0.0f* Time.deltaTime));
        // 총알은 등장하자마자 위쪽으로 퍼블릭 변수 sbspeed 만큼의 속도로 이동.
        //Debug.Log("총알발사");

    }

    void OnCollisionEnter2D(Collision2D col)//총알이 벽이나 적에게 부딪쳤을 시 발생하는 함수.
    {
        
        if (col.gameObject.tag == "enemy")
        {
            

            Instantiate (탄착폭발, transform.position, transform.rotation);
            Instantiate( 탄착폭발2, transform.position, transform.rotation);

            Destroy(this.gameObject);//이 총알 오브젝트를 삭제.

        }

        if (col.gameObject.tag == "화면벽")
        {
            

            Destroy(this.gameObject);//이 총알 오브젝트를 삭제.


        }

    }
 
}
