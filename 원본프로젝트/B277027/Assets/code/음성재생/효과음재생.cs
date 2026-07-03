using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 효과음재생 : MonoBehaviour {

    public AudioClip 효과음1;
    public AudioClip 효과음2;
    public AudioClip 효과음3;
    public AudioClip 효과음4;
    public AudioClip 효과음5;

    AudioSource myAudio; //컴퍼넌트에서 AudioSource가져오기

    // Use this for initialization
    void Start () {

        myAudio = GetComponent<AudioSource>();

    }

    public void 재생1()
    {

        myAudio.PlayOneShot(효과음1);
        
    }

    public void 재생2()
    {

        myAudio.PlayOneShot(효과음2);

    }

    public void 재생3()
    {

        myAudio.PlayOneShot(효과음3);

    }

    public void 재생4()
    {

        myAudio.PlayOneShot(효과음4);

    }

    public void 재생5()
    {

        myAudio.PlayOneShot(효과음5);

    }

}
