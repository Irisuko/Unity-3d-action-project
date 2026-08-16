using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    public Animator animator; // Animator 组件
    public WeaponHit weaponHitScript; // 关联 WeaponHit 脚本

    void Update()
    {
        // 检测攻击输入（例如，鼠标左键）
        if (Input.GetButtonDown("Fire1"))
        {
            Attack1();
        }
        // 检测攻击输入（例如，鼠标左键）
        if (Input.GetButtonDown("Fire2"))
        {
            Attack2();
        }
    }

    void Attack1()
    {
        // 触发攻击动画
        animator.SetTrigger("Attack1");
    }
    void Attack2()
    {
        // 触发攻击动画
        animator.SetTrigger("Attack2");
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
