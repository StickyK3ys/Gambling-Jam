using UnityEngine;

public class EnemySkillDisplay : MonoBehaviour
{
    public EnemyAttack enemyAttack;
    public string[] damageTypes = { "Physical", "Magical", "Soul" };

    public TMPro.TextMeshPro skillName;
    public TMPro.TextMeshPro damage;
    public TMPro.TextMeshPro damageType;

    public void initialize()
    {
        skillName.text = enemyAttack.name.ToString();
        damage.text = enemyAttack.damage.ToString();
        damageType.text = damageTypes[enemyAttack.damageType];
    }
}
