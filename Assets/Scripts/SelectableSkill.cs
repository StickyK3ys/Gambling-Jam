using Unity.VisualScripting;
using UnityEngine;

public class SelectableSkill : MonoBehaviour
{
    public Skill skill;
    public TMPro.TextMeshPro skillName;

    public void initialize()
    {
        skillName.text = skill.name;
    }

    // spawn
    // Inherit from Skill.cs

    // Wait for input from cards
}
