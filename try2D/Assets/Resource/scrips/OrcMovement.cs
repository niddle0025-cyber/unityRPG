using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OrcMovement : MonoBehaviour
{
    Rigidbody2D rb;
    SpriteRenderer spriteRenderer;
    DetectionZone detectionZone;
    Animator animator;

    public float speed = 2f;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        detectionZone = GetComponent<DetectionZone>();
        animator = GetComponent<Animator>();
    }

    void FixedUpdate()
    {
        Vector2 moveDirection = Vector2.zero;

        // 如果检测区里有对象（比如玩家）
        if (detectionZone.detectedObjs.Count > 0)
        {
            Transform target = detectionZone.detectedObjs[0].transform;
            Vector2 direction = (target.position - transform.position);

            if (direction.magnitude <= detectionZone.viewRadius)
            {
                moveDirection = direction.normalized;

                // 设置动画为走路
                OnWalk();

                // 控制朝向（左右翻转）
                if (direction.x > 0)
                    spriteRenderer.flipX = false;
                else if (direction.x < 0)
                    spriteRenderer.flipX = true;
            }
        }

        // 应用速度
        rb.velocity = moveDirection * speed;

        // 如果没有目标，就停下来
        if (moveDirection == Vector2.zero)
        {
            OnWalkStop();
        }
    }

    public void OnWalk()
    {
        animator.SetBool("isWalking", true);
    }

    public void OnWalkStop()
    {
        animator.SetBool("isWalking", false);
    }
}
