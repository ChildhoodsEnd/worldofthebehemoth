using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 점수매니저 : MonoBehaviour {

    public float 점수저장;
    public int 아이템먹은갯수;
    public int 적격추횟수;
    public int 사망횟수;
    public int 총알레벨저장;

    public static float 얻은점수저장;
    public static int 총알레벨저장2;

    // Use this for initialization
    void Start() {

        아이템먹은갯수 = 0;
        적격추횟수 = 0;
        사망횟수 = 0;

    }

    // Update is called once per frame
    void Update() {

        점수저장 = GameObject.Find("게임매니저").GetComponent<주인공정보>().얻은점수;
        총알레벨저장 = GameObject.Find("게임매니저").GetComponent<주인공정보>().총알레벨;

    }

    public void 아이템()
    {
        아이템먹은갯수++;
    }

    public void 적격추()
    {
        적격추횟수++;
    }

    public void 사망()
    {
        사망횟수++;
    }
    
    public void 얻은점수가져가기()
    {
        얻은점수저장 = 점수저장;
        총알레벨저장2 = 총알레벨저장;
    }

}
