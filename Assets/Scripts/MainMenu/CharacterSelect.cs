using UnityEngine;

public class CharacterSelect : MonoBehaviour
{
    public TitleScreenManager titleScreenManager;
    public string character;
    public int id;

    private void OnMouseOver()
    {
        if (!titleScreenManager.isChanging)
        {
            titleScreenManager.highlightedCharacter = character;
            titleScreenManager.highlightedID = id;
        }
    }
    private void OnMouseDown()
    {
        if (!titleScreenManager.isChanging)
        {
            titleScreenManager.targetCharacter = character;
        }
    }
}
