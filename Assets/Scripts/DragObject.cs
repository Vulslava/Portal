using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DragObject : MonoBehaviour
{
    public int Object;
    public float grabPower = 10f;
    public float throwPower = 10f;   //скорость толчка
    public float RayDistance = 2f;   //дистанция
    private bool Grab = false;   //ф-ция притяжения
    private bool Throw = false;   //ф-ция толчка
    public Transform offset;
    public Camera camera;
    RaycastHit hit;   //луч
    private void Start()
    {
        Object = 0;
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            Ray ray = camera.ScreenPointToRay(Input.mousePosition);
            Physics.Raycast(ray, out hit, RayDistance);
            if (hit.rigidbody)
            {
                Object = Object + 1;
                switch (Object)
                {
                    case 1:
                        Grab = true;
                        break;
                    case 2:
                        Grab = false;
                        break;
                    default:
                        break;
                }
                if (Object == 3)
                    Object = 0;
                if (Grab == false)
                    Object = 0;
            }
        }
        if (Input.GetMouseButtonDown(0))
            if (Grab)
                Object = 0;
        if (Input.GetMouseButtonDown(0))//если нажата лкм
            if (Grab)
            {
                Grab = false;
                Throw = true;
            }
        if (Grab)//ф-ция притяжения
            if (hit.rigidbody)
            {
                hit.rigidbody.velocity = (offset.position - (hit.transform.position + hit.rigidbody.centerOfMass)) * grabPower;
                hit.rigidbody.freezeRotation = true;
                hit.rigidbody.freezeRotation = false;
            }
        if (Throw)//ф-ция толчка
            if (hit.rigidbody)
            {
                hit.rigidbody.velocity = camera.ScreenPointToRay(Input.mousePosition).direction * throwPower / hit.rigidbody.mass;
                hit.rigidbody.freezeRotation = true;
                hit.rigidbody.freezeRotation = false;
                Throw = false;
            }
    }
}