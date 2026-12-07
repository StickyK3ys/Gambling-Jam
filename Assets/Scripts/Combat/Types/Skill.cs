using Unity.VisualScripting.FullSerializer;
using UnityEngine;

// Skills are more inheritable classes than they are normal classes, so that we can abuse virtual/override voids
[System.Serializable]
public class Skill
{
    // public Skill() { }
    public Card inputCard;
    public Player player;
    public virtual string name => null;

    public virtual void onUse(Enemy target) { }
    
    // used for special cards that might have special conds
    public virtual bool conditional() { return true; }
}

public class AttackSkill : Skill
{
    public override string name => "Attack";
    public override void onUse(Enemy target)
    {
        target.takeDamage(inputCard.uprightNumber, 0);
    }
}