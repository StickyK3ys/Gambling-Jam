using UnityEngine;
using System;
using UnityEditor.EditorTools;

[System.Serializable]
public class EnemyType
{
    public virtual EnemyAttack[] enemyAttacks => null;
    public virtual string enemyName => null;
    public virtual int maxHP => 0;

    // 3 damage types; Physical, Magical, Soul
    // dmg handles outgoing damage, dmgRes handles incoming damage
    public virtual float[] dmg => new float[] { 1, 1, 1 }; // percentage

    public virtual float[] dmgRes => new float[] { 1, 1, 1 }; // percentage

    // override this if the random attack pattern is turn based
    public virtual EnemyAttack generateRandomAttack()
    {
        System.Random rnd = new System.Random();
        if (enemyAttacks.Length > 0)
        {
            return enemyAttacks[rnd.Next(0, enemyAttacks.Length)];
        }
        else
        {
            return null;
        }
    }
}

public class BasicEnemyType : EnemyType
{
    public override EnemyAttack[] enemyAttacks => new EnemyAttack[]{ new BasicPhysEnemyAttack(this), new BasicMagEnemyAttack(this), new BasicSoulEnemyAttack(this) };
    public override string enemyName => "Basic";
    public override int maxHP => 16;

    // 3 damage types; Physical, Magical, Soul
    public override float[] dmg => new float[] { 1, 1, 1 }; // percentage

    public override float[] dmgRes => new float[] { 1, 1, 1 }; // percentage
}