using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    public Image healthImage; // 血条Image
    private float health = 200f; // 当前血量
    private float maxHealth = 200f; // 最大血量

    // 在玩家脚本中更新血量
    public void TakeDamage(float damage)
    {
        health -= damage;
        if (health < 0) health = 0; // 防止血量小于0
        UpdateHealthBar();
    }

    // 在玩家脚本中更新血量
    public void AddHealth(float addhealth)
    {
        health += addhealth;
        if (health > maxHealth) health = maxHealth; // 防止血量小于0
        UpdateHealthBar();
    }
    // 更新血条
    private void UpdateHealthBar()
    {
        // 根据血量和最大血量的比例，调整Image的宽度
        float fillAmount = health / maxHealth;
        healthImage.rectTransform.localScale = new Vector3(fillAmount, 1f, 1f); // 改变X轴的Scale
    }

    // 初始化血条
    private void Start()
    {
        UpdateHealthBar(); // 初始化时就更新一次血条
    }
}
