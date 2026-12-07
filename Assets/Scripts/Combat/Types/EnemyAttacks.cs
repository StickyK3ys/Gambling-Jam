using UnityEngine;
using System;

[System.Serializable]
public class EnemyAttack
{
    public EnemyType owner;
    public virtual int damage => 0;
    public virtual int damageType => 3;
    public virtual string name => "none";

    public EnemyAttack(EnemyType owner)
    {
        this.owner = owner;
    }

    public virtual void onUse(Player target) { target.takeDamage(damage, damageType); }
}

public class BasicPhysEnemyAttack : EnemyAttack
{
    public override int damage => 3;
    public override int damageType => 0;
    public override string name => "Basic Physical Attack";

    public BasicPhysEnemyAttack(EnemyType owner) : base(owner)
    {
        this.owner = owner;
    }
}

public class BasicMagEnemyAttack : EnemyAttack
{
    public override int damage => 3;
    public override int damageType => 1;
    public override string name => "Basic Magical Attack";
    public BasicMagEnemyAttack(EnemyType owner) : base(owner)
    {
        this.owner = owner;
    }
}

public class BasicSoulEnemyAttack : EnemyAttack
{
    public override int damage => 3;
    public override int damageType => 2;
    public override string name => "Basic Soul Attack";
    public BasicSoulEnemyAttack(EnemyType owner) : base(owner)
    {
        this.owner = owner;
    }
}