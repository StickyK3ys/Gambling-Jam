using UnityEngine;

public class MenuChangeButton : MonoBehaviour
{
    public TitleScreenManager titleScreenManager;
    public string nextMenu;

    private void OnMouseDown()
    {
        if (!titleScreenManager.isChanging) {
            StartCoroutine(titleScreenManager.ChangeMenu(nextMenu));
        }
    }
}
