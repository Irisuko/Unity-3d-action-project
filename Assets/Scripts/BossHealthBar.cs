using UnityEngine;
using UnityEngine.UI;

public class BossHealthBar : MonoBehaviour
{
    public Image healthBarImage;  // 血条前景图像
    public float maxHealth = 100f;     // 最大血量
    private float health;       // 当前血量
    public Transform npcTransform;     // NPC 的 Transform，用于确定血条的位置

    private void Start()
    {
        health = maxHealth;  // 初始化血量为最大血量
    }

    // 更新血条
    public void TakeDamage(float damageAmount)
    {
        health -= damageAmount;
        if (health < 0) health = 0;  // 血量不能低于0
        // 根据血量和最大血量的比例，调整Image的宽度
        float fillAmount = health / maxHealth;
        healthBarImage.rectTransform.localScale = new Vector3(fillAmount, 1f, 1f); // 改变X轴的Scale

    }

    private void Update()
    {

    }
}
