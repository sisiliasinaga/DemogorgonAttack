using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySeek : MonoBehaviour
{
    public float moveSpeed = 2f;
    Transform target;

    void Start()
    {
        target = Camera.main.transform;
    }

    void Update()
    {
        if (!target) return;

        Vector3 dir = (target.position - transform.position).normalized;
        dir.y = 0;

        transform.position += dir * moveSpeed * Time.deltaTime;
        transform.forward = dir;
    }
}
