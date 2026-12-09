using System.Collections;
using UnityEngine;
using TMPro;

public class BeginRun : MonoBehaviour
{
    public TitleScreenManager titleScreenManager;
    private bool hasFadedIn = false;
    private string targetCharacter;
    private int time = 10;

    private void Update()
    {
        if (titleScreenManager.targetCharacter != null && !hasFadedIn)
        {
            hasFadedIn = true;
            targetCharacter = titleScreenManager.targetCharacter;
            StartCoroutine(FadeOut());
        }

        if (targetCharacter != titleScreenManager.targetCharacter)
        {
            StartCoroutine(FadeIn());
        }
    }

    private IEnumerator FadeIn()
    {
        GetComponent<TextMeshPro>().color = new Color(1, 1, 1, 0);
        for (int i = 0; i < time; i++)
        {
            GetComponent<TextMeshPro>().color += new Color(0, 0, 0, 1f / time);
            yield return new WaitForSeconds(0.03f);
        }
    }

    private IEnumerator FadeOut()
    {
        GetComponent<TextMeshPro>().color = new Color(1, 1, 1, 1);
        for (int i = 0; i < time; i++)
        {
            GetComponent<TextMeshPro>().color -= new Color(0, 0, 0, 1f / time);
            yield return new WaitForSeconds(0.03f);
        }
    }

    private void OnMouseDown()
    {
        Player.cardsToDraw = 1;
        Player.money = 0;

        Player.dmg = new float[] { 1, 1, 1 };
        Player.dmgRes = new float[] { 1, 1, 1 };


        string[] faceCards = { "Page", "Knight", "Queen", "King" };
        string[] suits = { "Pentacles", "Swords", "Cups", "Wands" };
        Player.deck.Clear();
        for (int i = 0; i < 4; i++)
        {
            for (int j = 2; j <= 10; j++)
            {
                Player.deck.Add(new Card(j, suits[i], null));
            }
            for (int j = 0; j < 4; j++)
            {
                Player.deck.Add(new Card(11, suits[i], 11, suits[i], faceCards[j], faceCards[j]));
            }
        }

        // manually initialize major arcana and skills based on unit
    }
}
