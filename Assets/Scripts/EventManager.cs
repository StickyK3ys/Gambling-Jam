using UnityEngine;
using System.Collections.Generic;
using System;

public class EventManager : MonoBehaviour
{
    [SerializeField] private Player player;

    [SerializeField] private SelectableCard clonableCard;
    private List<SelectableCard> clonedCards = new List<SelectableCard>();
    private int emptyCards;

    [SerializeField] private SelectableSkill clonableSkill;
    private List<SelectableSkill> clonedSkills = new List<SelectableSkill>();

    System.Random rnd = new System.Random();

    private string gameState = "playerTurnStart";

    void playerTurnStart()
    {
        // Instantiate Selectable Cards
        emptyCards = 0;

        for (int i = 0; i < player.cardsToDraw; i++)
        {
            SelectableCard tempClonedCard = Instantiate(clonableCard);
            tempClonedCard.card = player.deck[rnd.Next(0, player.deck.Count)];
            tempClonedCard.transform.position = new Vector3(1 + (i * 2), -3, 0);
            tempClonedCard.id = i;
            tempClonedCard.initialize();
            clonedCards.Add(tempClonedCard);
        }

        // Instantiate Skills
        for (int i = 0; i < player.skills.Count; i++)
        {
            SelectableSkill tempClonedSkill = Instantiate(clonableSkill);
            tempClonedSkill.skill = player.skills[i];
            tempClonedSkill.transform.position = new Vector3(-1.5f + (-2.75f * (float)Math.Floor(i / 2d)), -2 + (-2 * (i % 2)), 0);
            tempClonedSkill.skill.player = player;
            tempClonedSkill.initialize();
            clonedSkills.Add(tempClonedSkill);
        }

        gameState = "playerTurn";
    }

    void playerTurnEnd()
    {


        gameState = "enemyTurnStart";
    }

    void enemyTurnStart()
    {

    }

    void enemyTurnEnd()
    {

    }

    //

    public void deleteCard(int index)
    {
        Destroy(clonedCards[index].transform.root.gameObject);
        clonedCards[index] = null;
        emptyCards++;
    }

    //

    private void Update()
    {
        if (gameState == "playerTurnStart")
        {
            playerTurnStart();
        }
        else if (gameState == "playerTurn")
        {
            if (emptyCards == clonedCards.Count)
            {
                playerTurnEnd();
            }
        }
        else if (gameState == "enemyTurnStart")
        {
            enemyTurnStart();
        }
    }
}
