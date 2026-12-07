using UnityEngine;
using System;

public class Enemy : MonoBehaviour
{
    public EnemyType enemyType;

    public int hp;

    public void spawn()
    {
        hp = enemyType.maxHP;
    }

    public void takeDamage(int damage, int damageType)
    {
        if (damageType == 3) // true damage
        {
            hp -= (int)Math.Round((double)damage);
        }
        else
        {
            hp -= (int)Math.Round(damage * enemyType.dmgRes[damageType]);
        }
    }
}
