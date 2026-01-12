using System.Collections;
using System.Collections.Generic;
using UnityEditor.Build.Content;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [Header("Seek")]
    public float moveSpeed = 2.5f;
    public float rotateSpeed = 540f;

    [Header("Combat")]
    public int maxHP = 2;
    public float killRadius = 1.3f;

    [Header("Hit Reaction")]
    public float stunDuration = 0.7f;
    public float knockbackDuration = 0.2f;

    private Transform target;
    private int hp;

    private float stunTimer;
    private float knockbackTimer;
    private Vector3 knockbackVel;

    private bool isDead;

    public void Init(Transform playerTarget)
    {
        target = playerTarget;
        hp = maxHP;
    }

    private void Update()
    {
        if (isDead || target == null) return;

        float dist = Vector3.Distance(transform.position, target.position);
        if (dist <= killRadius)
        {
            GameManager.Instance.GameOver();
            return;
        }

        if (stunTimer > 0f)
        {
            stunTimer -= Time.deltaTime;
            return;
        }

        if (knockbackTimer > 0f)
        {
            knockbackTimer -= Time.deltaTime;
            transform.position += knockbackVel * Time.deltaTime;
            return;
        }

        // Movement
        Vector3 toTarget = (target.position - transform.position);
        toTarget.y = 0f;

        if (toTarget.sqrMagnitude > 0.01f)
        {
            Vector3 moveDir = toTarget.normalized;
            transform.position += moveDir * moveSpeed * Time.deltaTime;

            Quaternion targetRot = Quaternion.LookRotation(moveDir, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRot, rotateSpeed * Time.deltaTime);
        }
    }

    public void TakeHit(Vector3 fromPosition, float knockbackStrength)
    {
        if (isDead) return;
        hp--;

        stunTimer = stunDuration;

        Vector3 away = (transform.position - fromPosition);
        away.y = 0f;
        away = away.sqrMagnitude > 0.001f ? away.normalized : transform.forward;

        knockbackTimer = knockbackDuration;
        knockbackVel = away * (knockbackStrength / Mathf.Max(0.05f, knockbackDuration));

        if (hp <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        isDead = true;

        GameManager.Instance.AddScore(10);
        Destroy(gameObject, 0.05f);
    }
}
