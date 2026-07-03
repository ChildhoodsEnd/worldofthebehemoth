using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;


public class joystick : MonoBehaviour, IDragHandler, IPointerDownHandler, IPointerUpHandler //온포인트다운,업,드래그를 이용하여 만들었다.
{
    public Image 백그라운드이미지;
    public Image 조이스틱이미지;
    private Vector3 인풋벡터;

    public float 오차허용범위x;
    public float 오차허용범위y;

    public virtual void OnDrag(PointerEventData 패드1)
    {
        Vector2 pos;

        if(RectTransformUtility.ScreenPointToLocalPointInRectangle(백그라운드이미지.rectTransform, 패드1.position, 패드1.pressEventCamera, out pos) == true)
        {
            pos.x = (pos.x / 백그라운드이미지.rectTransform.sizeDelta.x);
            pos.y = (pos.y / 백그라운드이미지.rectTransform.sizeDelta.y);

            float x2 = 2*pos.x;
            float y2 = 2*pos.y;

            인풋벡터 = new Vector3(x2  , y2  ,0);
            인풋벡터 = (인풋벡터.magnitude > 1.0f) ? 인풋벡터.normalized : 인풋벡터;

            조이스틱이미지.rectTransform.anchoredPosition 
                = new Vector3(인풋벡터.x * (백그라운드이미지.rectTransform.sizeDelta.x / 2), 인풋벡터.y * (백그라운드이미지.rectTransform.sizeDelta.y / 2));

            //일정 이상 패드를 움직이지 않으면 조작이 되지 않는다.
            if(인풋벡터.x < 오차허용범위x && 인풋벡터.x > -오차허용범위x)
            {
                인풋벡터.x = 0.0f;
            }

            if (인풋벡터.y < 오차허용범위y && 인풋벡터.y > -오차허용범위y)
            {
                인풋벡터.y = 0.0f;
            }

        }

    }

    public virtual void OnPointerDown(PointerEventData 패드1)//패드를 누르면 onDrag 함수가 발동하며 조작이 된다.
    {
        OnDrag(패드1);
    }

    public virtual void OnPointerUp(PointerEventData 패드1)//패드에서 손 떼면 인풋벡터값 초기화.
    {
        인풋벡터 = Vector3.zero;
        조이스틱이미지.rectTransform.anchoredPosition = Vector3.zero;
    }
   
    public float 수평값얻기()//인풋벡터 x값을 얻는다.
    {
        return 인풋벡터.x;
    }

    public float 수직값얻기()//인풋벡터 y값을 얻는다.
    {
        return 인풋벡터.y;
    }

    public void 터치초기화(PointerEventData 패드1)
    {
        인풋벡터 = Vector3.zero;
        조이스틱이미지.rectTransform.anchoredPosition = Vector3.zero;
    }

}
