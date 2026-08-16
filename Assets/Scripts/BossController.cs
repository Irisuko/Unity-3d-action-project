using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossController : MonoBehaviour
{
    public float attackRange = 2f;  // 攻击范围
    public float detectionRange = 12f;  // 玩家探测范围
    public float attackCooldown = 2f;  // 攻击冷却时间
    private float attackTimer = 0f;  // 攻击计时器
    public float walkRange = 5f;  // 自由走动的范围
    public float walkSpeed = 2f;  // 自由走动时的速度
    public float chaseSpeed = 4f;  // 追击玩家时的速度
    private float health = 100f;  // NPC 血量
    private bool isDead = false;  // NPC 是否死亡的标志
    public BossHealthBar BosshealthBar; // 血条脚本引用
    private GameObject player;  // 玩家对象
    private Animator animator;  // NPC 的 Animator 组件
    public AudioClip hitSound;  // 击打声音
    public AudioClip footstepClip; // 行走音效
    private AudioSource audioSource;
    private Vector3 randomTarget;  // 自由走动的目标位置
    private Vector3 lastWalkDirection;  // 记录上次行走的方向，用于保持旋转
    public Action OnDie;
    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");  // 获取玩家对象
        animator = GetComponent<Animator>();  // 获取 NPC 动画控制器

        // 设置初始随机目标
        SetRandomTarget();
        //获取行走音效
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if (isDead) return;  // 如果 NPC 死亡，跳过后续逻辑

        if (player != null)
        {
            // 计算玩家与 NPC 之间的距离
            float distanceToPlayer = Vector3.Distance(transform.position, player.transform.position);

            // 如果玩家进入了探测范围
            if (distanceToPlayer <= detectionRange)
            {
                // 计算朝向玩家的方向
                Vector3 direction = (player.transform.position - transform.position).normalized;

                // 让 NPC 面朝玩家的方向
                FacePlayer(direction);

                // 如果距离玩家较远，NPC 追击
                if (distanceToPlayer > attackRange)
                {
                    // 播放跑步动画
                    audioSource.pitch = 1.5f;
                    PlayFootstep();
                    animator.SetFloat("Speed", 2f);  // 跑步动画
                    transform.Translate(direction * Time.deltaTime * chaseSpeed, Space.World);  // 追击玩家
                }
                else
                {
                    animator.SetFloat("Speed", 0f);
                    // 播放攻击动画
                    AttackPlayer();
                }
            }
            else
            {
                // 玩家不在范围内，进行自由走动
                RandomWalk();
            }
        }

        // 更新攻击计时器，减少冷却时间
        if (attackTimer > 0f)
        {
            attackTimer -= Time.deltaTime;
        }
    }

    // 攻击玩家
    void AttackPlayer()
    {
        if (attackTimer <= 0f) // 检查冷却时间是否结束
        {
            // 播放攻击动画
            animator.SetTrigger("Attack");

            // 检测攻击范围内的碰撞体
            Collider[] hitColliders = Physics.OverlapSphere(transform.position, attackRange);
            foreach (var hitCollider in hitColliders)
            {
                if (hitCollider.CompareTag("Player"))
                {
                    // 如果碰到玩家，调用玩家的 TakeDamage 方法造成伤害
                    PlayerMove playerScript = hitCollider.GetComponent<PlayerMove>();
                    if (playerScript != null)
                    {
                        playerScript.TakeDamage(10f); // 假设伤害值为 10
                    }
                }
            }

            // 重置攻击冷却计时器
            attackTimer = attackCooldown;
        }
    }


    // 处理玩家受到伤害
    public void TakeDamage(float damageAmount)
    {
        if (isDead)
        {
            return;
        }
        if (hitSound != null)
        {
            audioSource.PlayOneShot(hitSound);
        }
        // 执行掉血操作
        health -= damageAmount;
        BosshealthBar.TakeDamage(damageAmount); // 更新 NPC 的血条

        // 如果生命值降到 0，触发死亡动画
        if (health <= 0)
        {
            animator.SetTrigger("Die"); // 死亡动画
            isDead = true; // 设置死亡状态
            OnDie?.Invoke();
            health = 0;
            Invoke("DisableNPC", 1f); // 假设死亡动画时间为 1 秒
            // 找到玩家并给玩家回血
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            PlayerMove playerMove = player.GetComponent<PlayerMove>();
            playerMove.Heal(30f); // 调用玩家的回血方法
            Debug.Log("Player healed by " + "30" + " due to NPC death.");
        }

        // 播放受击动画
        if (!isDead)
        {
            animator.SetTrigger("GetHit");
        }
    }


    // 让 NPC 面朝玩家方向
    void FacePlayer(Vector3 direction)
    {
        direction.y = 0f;
        // 计算目标旋转角度
        Quaternion targetRotation = Quaternion.LookRotation(direction);

        // 平滑过渡旋转
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 10f);
    }
    float elTime;
    // NPC 自由走动
    void RandomWalk()
    {
        elTime += Time.deltaTime;
        audioSource.pitch = 1f;
        // 播放走路动画
        animator.SetFloat("Speed", 0.3f);  // 走路动画
        PlayFootstep();
        // 判断是否到达当前目标点，如果到达则设置新的随机目标
        if (Vector3.Distance(transform.position, randomTarget) < 0.5f || elTime > 3f)
        {
            elTime = 0f;
            SetRandomTarget();  // 设置新的目标点
        }

        // 计算朝向目标点的方向
        Vector3 direction = (randomTarget - transform.position).normalized;

        // 更新最后行走的方向，用于面朝行走方向
        lastWalkDirection = direction;

        // 朝着目标点移动
        transform.Translate(direction * Time.deltaTime * walkSpeed, Space.World);

        // 保持 NPC 朝向行走的方向
        FacePlayer(lastWalkDirection);
    }

    // 设置新的随机目标点
    void SetRandomTarget()
    {
        // 随机生成一个目标点，范围在 NPC 当前的位置附近
        randomTarget = transform.position + new Vector3(UnityEngine.Random.Range(-walkRange, walkRange), 0, UnityEngine.Random.Range(-walkRange, walkRange));
    }
    //播放行走音效
    void PlayFootstep()
    {
        if (footstepClip != null && !audioSource.isPlaying)
        {
            audioSource.PlayOneShot(footstepClip);
        }
    }
    // 禁用 NPC 的 GameObject 使其消失
    private void DisableNPC()
    {
        gameObject.SetActive(false);  // 禁用 NPC 的 GameObject

    }

}