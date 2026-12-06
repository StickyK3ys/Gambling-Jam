using Unity.VisualScripting;
using UnityEngine;

// very basic, used as input for a skill
[System.Serializable]
public class Card
{
    // used to initialize same side cards
    public Card(int uprightNumber, string uprightSuit, string uprightFace)
    {
        this.uprightNumber = uprightNumber;
        this.uprightSuit = uprightSuit;
        this.uprightFace = uprightFace;

        this.reversedNumber = uprightNumber;
        this.reversedSuit = uprightSuit;
        this.reversedFace = uprightFace;
    }

    // used to initialize different side normal cards
    public Card(int uprightNumber, string uprightSuit, int reversedNumber, string reversedSuit)
    {
        this.uprightNumber = uprightNumber;
        this.uprightSuit = uprightSuit;

        this.reversedNumber = reversedNumber;
        this.reversedSuit = reversedSuit;
    }

    // used to initialize different side face cards
    public Card(int uprightNumber, string uprightSuit, int reversedNumber, string reversedSuit, string uprightFace, string reversedFace)
    {
        this.uprightNumber = uprightNumber;
        this.uprightSuit = uprightSuit;

        this.reversedNumber = reversedNumber;
        this.reversedSuit = reversedSuit;

        this.uprightFace = uprightFace;

        this.reversedFace = reversedFace;
    }

    public int uprightNumber;
    public string uprightFace;
    public string uprightSuit;

    public int reversedNumber;
    public string reversedFace;
    public string reversedSuit;
}
