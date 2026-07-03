using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 대화창제어 : MonoBehaviour {

    public GameObject 다음대화창;
    //public GameObject 지금대화창;

    public void 다음으로버튼()
    {
        Destroy(this.gameObject);
        GameObject exist = Instantiate(다음대화창, transform.position, transform.rotation) as GameObject;
    }

    public void 진행재개()
    {
        Destroy(this.gameObject);
        GameObject.Find("Main Camera").GetComponent<카메라무브>().게임진행상태on();
    }

    public void 첫표적()
    {
        Destroy(this.gameObject);
        GameObject.Find("이벤트용잡몹").GetComponent<이벤트용잡몹등장>().몹생성이벤트();
    }

    public void 첫이동()
    {
        Destroy(this.gameObject);
        GameObject.Find("이동이벤트").GetComponent<이벤트용잡몹등장>().몹생성이벤트();
    }
    
    public void 첫충전()
    {
        Destroy(this.gameObject);
        GameObject.Find("player").GetComponent<exceedChange>().아이템회복();
        GameObject.Find("player").GetComponent<exceedChange>().아이템회복();
        GameObject.Find("player").GetComponent<exceedChange>().아이템회복();
        GameObject.Find("player").GetComponent<exceedChange>().아이템회복();
        GameObject.Find("player").GetComponent<exceedChange>().아이템회복();
        GameObject.Find("player").GetComponent<exceedChange>().아이템회복();
        GameObject.Find("익시드관리자").GetComponent<익시드튜토리얼>().튜토리얼시작();
    }

    public void 튜토리얼나가기()
    {
        GameObject exist = Instantiate(다음대화창, transform.position, transform.rotation) as GameObject;
    }

}
