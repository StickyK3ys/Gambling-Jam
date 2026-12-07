using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using System;

public class Player : MonoBehaviour
{
    // Includes health, includes deck, includes skills. Reference place
    // public List<Card> deck = new List<Card>();
    public List<Card> deck = new List<Card> { new Card(2, "wands", null), new Card(6, "pentacles", 3, "pentacles"), new Card(8, "swords", 10, "cups", "king", "queen"), };
    public int cardsToDraw = 1;

    //public List<Skill> skills = new List<Skill>();
    public List<Skill> skills = new List<Skill> { new AttackSkill(), new AttackSkill() };
    public int HP;

    public float[] dmg = { 1, 1, 1 };
    public float[] dmgRes = { 1, 1, 1 };

    public void takeDamage(int damage, int damageType)
    {
        if (damageType == 3) // true damage
        {
            HP -= (int)Math.Round((double)damage);
        }
        else
        {
            HP -= (int)Math.Round(damage * dmgRes[damageType]);
        }
    }
}
