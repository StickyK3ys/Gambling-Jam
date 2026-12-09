using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using System;
using UnityEditorInternal;

public class Player : MonoBehaviour
{
    // Includes health, includes deck, includes skills. Reference place
    // public List<Card> deck = new List<Card>();
    public static List<Card> deck = new List<Card>();
    public static int cardsToDraw = 1;

    public static List<MajorArcana> majorArcana = new List<MajorArcana>();

    public static int money = 0;

    //public List<Skill> skills = new List<Skill>();
    public static List<Skill> skills = new List<Skill>();
    public static int HP;

    public static float[] dmg = { 1, 1, 1 };
    public static float[] dmgRes = { 1, 1, 1 };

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
