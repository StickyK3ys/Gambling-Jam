using UnityEngine;

public class Status
{
    public virtual int Count => 0;
    public virtual int MaxCount => 0;


    public virtual void TurnStart() { }
    public virtual void TurnEnd() { }
    public virtual void SkillUse() { }
}
