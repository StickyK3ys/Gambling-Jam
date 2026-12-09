using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using System;
using System.Linq;
using TMPro;

public class TitleScreenManager : MonoBehaviour
{
    public MenuSet[] menuSets;
    public bool isChanging = false;
    private bool isChangingDisplay = false;
    private int index = 0;
    private float time = 10;

    public string highlightedCharacter = "Void";
    public string targetCharacter;

    private string displayedCharacter = "Void";
    public GameObject spriteDisplay;
    public Sprite[] sprites;
    public int highlightedID = 0;

    private void Start()
    {
        spriteDisplay.GetComponent<SpriteRenderer>().sprite = sprites[0];
    }

    public IEnumerator ChangeMenu(string nextMenu)
    {
        isChanging = true;
        int indexToChange = -1;
        for (int i = 0; i < menuSets.Count(); i++)
        {
            if (nextMenu == menuSets[i].name)
            {
                indexToChange = i;
                break;
            }
        }

        if (indexToChange != -1)
        {
            // fade out
            for (int j = 0; j < time; j++)
            {
                for (int i = 0; i < menuSets[index].gameObjects.Count(); i++)
                {
                    if (menuSets[index].gameObjects[i].GetComponent<SpriteRenderer>())
                    {
                        menuSets[index].gameObjects[i].GetComponent<SpriteRenderer>().color -= new Color(0, 0, 0, (1f / time));
                    }
                    else if (menuSets[index].gameObjects[i].GetComponent<TextMeshPro>())
                    {
                        menuSets[index].gameObjects[i].GetComponent<TextMeshPro>().color -= new Color(0, 0, 0, (1f / time));
                    }
                }
                yield return new WaitForSeconds(0.03f);
            }

            menuSets[index].isActive = false;
            int originalIndex = index;
            index = indexToChange;
            menuSets[index].isActive = true;

            for (int i = 0; i < menuSets[index].gameObjects.Count(); i++)
            {
                menuSets[index].gameObjects[i].SetActive(true);
            }

            // fade in
            for (int j = 0; j < time; j++)
            {
                for (int i = 0; i < menuSets[index].gameObjects.Count(); i++)
                {
                    if (menuSets[index].gameObjects[i].GetComponent<SpriteRenderer>())
                    {
                        menuSets[index].gameObjects[i].GetComponent<SpriteRenderer>().color += new Color(0, 0, 0, (1f / time));
                    }
                    else if (menuSets[index].gameObjects[i].GetComponent<TextMeshPro>())
                    {
                        menuSets[index].gameObjects[i].GetComponent<TextMeshPro>().color += new Color(0, 0, 0, (1f / time));
                    }
                }
                yield return new WaitForSeconds(0.03f);
            }

            for (int i = 0; i < menuSets[originalIndex].gameObjects.Count(); i++)
            {
                menuSets[originalIndex].gameObjects[i].SetActive(false);
            }
        }
        isChanging = false;
    }

    public void Update()
    {
        if (index == 1 && displayedCharacter != highlightedCharacter && !isChangingDisplay) // character menu
        {
            isChangingDisplay = true;
            StartCoroutine(ChangeDisplay(highlightedCharacter, highlightedID));
        }
    }

    public IEnumerator ChangeDisplay(string nextCharacter, int id)
    {
        float shiftAmount = 1.5f;

        // fade out and scroll to the left
        spriteDisplay.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 1);
        for (int i = 0; i < time; i++)
        {
            spriteDisplay.transform.position += new Vector3(-(shiftAmount / time), 0, 0);
            spriteDisplay.GetComponent<SpriteRenderer>().color -= new Color(0, 0, 0, 1f / time);
            yield return new WaitForSeconds(0.03f);
        }

        // switch portrait
        spriteDisplay.transform.position += new Vector3(shiftAmount * 2, 0, 0);
        displayedCharacter = nextCharacter;
        spriteDisplay.GetComponent<SpriteRenderer>().sprite = sprites[id];

        // fade in and scroll from the right
        for (int i = 0; i < time; i++)
        {
            spriteDisplay.transform.position += new Vector3(-(shiftAmount / time), 0, 0);
            spriteDisplay.GetComponent<SpriteRenderer>().color += new Color(0, 0, 0, 1f / time);
            yield return new WaitForSeconds(0.03f);
        }
        spriteDisplay.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 1);

        isChangingDisplay = false;
    }
}

[System.Serializable]
public class MenuSet
{
    public GameObject[] gameObjects;
    public string name;
    public bool isActive = false;
}