using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float sprintSpeed = 10f;       // 按住Shift时的加速速度
    public float jumpForce = 6f;         // 跳跃力度
    public float attackCooldown = 2f;  // 攻击冷却时间
    public HealthBar healthBar; // 血条脚本引用
    private Rigidbody rb;
    private bool isGrounded;             // 检查是否接触地面
    private bool isDefending = false;   // 防御状态
    private float health = 200f;         // 玩家健康值
    private float maxHealth = 200f;         // 玩家健康值
    private float attackTimer = 0f;  // 攻击计时器
    private bool isDead = false;  // NPC 是否死亡的标志
    public AudioClip footstepClip; // 行走音效
    public AudioClip hitSound;  // 击打声音
    private bool iswalking = false;
    private AudioSource audioSource;
    public Animator animator; // Animator 组件
    public WeaponHit weaponHitScript; // 关联 WeaponHit 脚本
    // Start is called before the first frame update
    void Start()
    {
        // 获取刚体组件
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if (isDead) return;  // 如果 NPC 死亡，跳过后续逻辑
        if (iswalking) PlayFootstep();
        // 获取玩家的输入
        float moveX = Input.GetAxis("Horizontal"); // A/D 或 左/右箭头
        float moveZ = Input.GetAxis("Vertical");   // W/S 或 上/下箭头
        // 获取摄像头的朝向
        Vector3 cameraForward = Camera.main.transform.forward;
        Vector3 cameraRight = Camera.main.transform.right;

        // 取消y轴的偏移，这样只有水平方向的影响
        cameraForward.y = 0f;
        cameraRight.y = 0f;

        // 计算相对于摄像头的移动方向
        Vector3 movement = cameraForward * moveZ + cameraRight * moveX;
        movement = movement.normalized; // 保证移动方向是单位向量

        // 判断是否按下Shift键，如果按下，使用加速速度
        float currentMoveSpeed = Input.GetKey(KeyCode.LeftShift) ? sprintSpeed : moveSpeed;
        audioSource.pitch = Input.GetKey(KeyCode.LeftShift) ? 1.5f : 1.2f;
        if (movement.magnitude > 0)
        {
            // 使用刚体来平滑移动角色
            rb.MovePosition(rb.position + movement * currentMoveSpeed * Time.deltaTime);

            // 改变角色的面部朝向
            Quaternion targetRotation = Quaternion.LookRotation(movement);
            //rb.MoveRotation(Quaternion.Slerp(rb.rotation, targetRotation, 0.1f));
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 0.1f);

            // 设置动画参数
            animator.SetFloat("Speed", movement.magnitude); // 设置Speed参数来控制走路/跑步的动画
            animator.SetBool("isRunning", Input.GetKey(KeyCode.LeftShift)); // 如果按下Shift键则为跑步

            if (isGrounded)
            {
                iswalking = true;
            }
            else
            {
                iswalking = false;
            }
        }
        else
        {
            iswalking = false;
            animator.SetFloat("Speed", movement.magnitude);
        }

        // 跳跃功能
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse); // 添加向上的力实现跳跃
        }

        // 攻击功能
        if (Input.GetButtonDown("Fire1")) // 通常 "Fire1" 为鼠标左键或Ctrl键
        {
            if (attackTimer <= 0f) // 检查冷却时间是否结束
            {
                // 触发攻击动画
                animator.SetTrigger("Attack1");
                // 重置攻击冷却计时器
                attackTimer = attackCooldown;
            }
        }

        // 攻击功能 - 使用鼠标右键（"Fire2" 默认是右键）
        if (Input.GetButtonDown("Fire2")) // 鼠标右键
        {
            if (attackTimer <= 0f) // 检查冷却时间是否结束
            {
                // 触发攻击动画
                animator.SetTrigger("Attack2");
                // 重置攻击冷却计时器
                attackTimer = attackCooldown;
            }
        }

        // 防御功能 - 使用Ctrl键防御
        if (Input.GetKeyDown(KeyCode.LeftControl)) // 按下Ctrl键
        {
            isDefending = true; // 开始防御
            animator.SetBool("isDefending", isDefending); // 设置防御状态
        }

        // 结束防御，退出防御状态
        if (Input.GetKeyUp(KeyCode.LeftControl)) // 松开Ctrl键
        {
            isDefending = false; // 结束防御
            animator.SetBool("isDefending", isDefending); // 设置防御状态为false
        }

        // 更新攻击计时器，减少冷却时间
        if (attackTimer > 0f)
        {
            attackTimer -= Time.deltaTime;
        }

    }

    // 处理玩家受到伤害
    public void TakeDamage(float damageAmount)
    {
        if (isDead)
            return;

        if (!isDefending)
        {
            StartCoroutine(DelayedDamage(damageAmount)); // 启动协程，延迟掉血
        }
    }

    // Coroutine 来延迟执行掉血操作
    private IEnumerator DelayedDamage(float damageAmount)
    {

        animator.SetTrigger("GetHit");  // 播放受击动画

        // 等待 0.2 秒钟
        yield return new WaitForSeconds(0.2f);
        if (hitSound != null)
        {
            audioSource.PlayOneShot(hitSound);
        }
        // 执行掉血操作
        health -= damageAmount;
        healthBar.TakeDamage(damageAmount);
        // 如果生命值降到0，触发死亡动画
        if (health <= 0)
        {
            animator.SetTrigger("Die"); // 死亡动画
            OnDie?.Invoke();
            isDead = true;  // 设置死亡状态
            health = 0;
        }
    }
    public Action OnDie;
    // 新增的回血方法
    public void Heal(float healAmount)
    {
        if (isDead) return; // 死亡后无法回血

        health += healAmount;
        if(health > maxHealth)
        {
            health = maxHealth;
        }
        healthBar.AddHealth(healAmount); // 更新血条
    }
    void PlayFootstep()
    {
        if (footstepClip != null && !audioSource.isPlaying)
        {
            audioSource.PlayOneShot(footstepClip);
        }
    }
    void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground")) // 如果碰到地面
        {
            isGrounded = true;
        }
    }
    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground")) // 离开地面
        {
            isGrounded = false;
        }
    }

    // 动画事件调用的方法：启用 Collider
    public void EnableWeaponCollider()
    {
        if (weaponHitScript != null)
        {
            weaponHitScript.EnableCollider();
        }
    }

    // 动画事件调用的方法：禁用 Collider
    public void DisableWeaponCollider()
    {
        if (weaponHitScript != null)
        {
            weaponHitScript.DisableCollider();
        }
    }
}
