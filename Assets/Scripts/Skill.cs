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

    public virtual void onUse() { }
    
    // used for special cards that might have special conds
    public virtual void conditional() { }
}

public class AttackSkill : Skill
{
    public override string name => "Attack";
    public override void onUse()
    {
        Debug.Log("used skill with card power of " + inputCard.uprightNumber);
    }
}