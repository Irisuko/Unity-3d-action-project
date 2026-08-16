using UnityEngine;
using System.Collections.Generic;

public class WeaponHit : MonoBehaviour
{
    public float damageAmount = 10f; // 伤害值
    public LayerMask npcLayer; // NPC 和 Boss 所在的 Layer

    private HashSet<GameObject> hitNPCs = new HashSet<GameObject>();
    private Collider weaponCollider;

    void Start()
    {
        weaponCollider = GetComponent<Collider>();
        if (weaponCollider != null)
        {
            weaponCollider.enabled = false; // 初始时禁用 Collider
        }
    }

    // 当其他 Collider 进入触发器时调用
    private void OnTriggerEnter(Collider other)
    {
        // 检查是否为 NPC Layer 中的对象
        if (((1 << other.gameObject.layer) & npcLayer) != 0)
        {
            // 防止对同一 NPC 多次伤害
            if (hitNPCs.Contains(other.gameObject))
            {
                return;
            }

            // 尝试获取 NPCController 或 BossController 组件
            NPCController npcScript = other.GetComponent<NPCController>();
            BossController bossScript = other.GetComponent<BossController>();

            if (npcScript != null)
            {
                npcScript.TakeDamage(damageAmount);
                Debug.Log("WeaponHit: Hit NPC " + other.name + " for " + damageAmount + " damage.");
                hitNPCs.Add(other.gameObject);
            }
            if (bossScript != null)
            {
                bossScript.TakeDamage(damageAmount);
                Debug.Log("WeaponHit: Hit Boss " + other.name + " for " + damageAmount + " damage.");
                hitNPCs.Add(other.gameObject);
            }
        }
    }

    // 动画事件调用的方法：启用 Collider
    public void EnableCollider()
    {
        if (weaponCollider != null)
        {
            weaponCollider.enabled = true;
        }
    }

    // 动画事件调用的方法：禁用 Collider
    public void DisableCollider()
    {
        if (weaponCollider != null)
        {
            weaponCollider.enabled = false;
            hitNPCs.Clear(); // 清空已命中的 NPC 记录
        }
    }
}
