using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WillsPower : MonoBehaviour
{
    public float range = 15f;
    public float force = 10f;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = new Ray(transform.position, transform.forward);
            if (Physics.Raycast(ray, out RaycastHit hitInfo, range))
            {
                Rigidbody rb = hitInfo.collider.GetComponentInParent<Rigidbody>();
                if (rb != null)
                {
                    Vector3 dir = (hitInfo.point - Camera.main.transform.position).normalized;
                    rb.AddForce(dir * force, ForceMode.Impulse);
                }
            }
        }
    }
}
