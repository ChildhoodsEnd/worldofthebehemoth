using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class 터치스틱 : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{

	// Use this for initialization
	void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
		
	}

    public virtual void OnPointerDown(PointerEventData 패드1)
    {
        GameObject.Find("백그라운드").GetComponent<joystick>().OnDrag(패드1);
    }

    public virtual void OnPointerUp(PointerEventData 패드1)
    {
        GameObject.Find("백그라운드").GetComponent<joystick>().터치초기화(패드1);
    }
}
