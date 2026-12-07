using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class SelectableCard : MonoBehaviour
{
    public Card card;
    public TMPro.TextMeshPro number;
    public TMPro.TextMeshPro suit;
    public TMPro.TextMeshPro face;
    public BoxCollider2D collider;
    public EventManager eventManager;

    public int id;

    private bool canBePickedUp = false;
    private bool isHeld;
    private bool isMoving;
    private Vector3 savedPos;
    private Vector3 savedScale;

    // Turn start, must spawn
    // must inherit some amount of traits from Card.cs
    public void initialize()
    {
        number.text = card.uprightNumber.ToString();
        suit.text = card.uprightSuit;
        face.text = card.uprightFace;
        canBePickedUp = true;
    }

    // Can be dragged to skills, once all selectable cards are gone, turn end
    void OnMouseDown()
    {
        if (canBePickedUp)
        {
            isHeld = true;
            savedPos = transform.position;
            savedScale = transform.localScale;
            StartCoroutine(readyingMove(10));
        }
    }

    void OnMouseDrag()
    {
        if (canBePickedUp)
        {
            transform.position = new Vector3(Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue()).x, Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue()).y, 0);
        }
    }

    // generally used for handling if a card is not placed on a skill
    void OnMouseUp()
    {
        if (canBePickedUp && !collider.IsTouchingLayers(6)) // layer 6 is skills
        {
            isHeld = false;
            canBePickedUp = false;
            StartCoroutine(returnToOriginalPos(20));
        }
    }

    // detects if the respective card is placed on a skill
    void OnTriggerStay2D(Collider2D collision)
    {
        GameObject targetCollision = collision.gameObject;
        if (targetCollision.layer == 6 && !isHeld && !isMoving && targetCollision.GetComponent<SelectableSkill>().skill.conditional()) 
        {
            if (targetCollision.GetComponent<SelectableSkill>() != null)
            {
                targetCollision.GetComponent<SelectableSkill>().skill.inputCard = card;
                targetCollision.GetComponent<SelectableSkill>().skill.onUse(eventManager.enemy);
            }
            eventManager.deleteCard(id);
        }
    }

    // shrinks for better visual clarity
    IEnumerator readyingMove(int speed)
    {
        for (int i = 0; i < speed; i++)
        {
            if (!isHeld)
            {
                break;
            }
            transform.localScale -= new Vector3(transform.localScale.x / 1.2f / speed, transform.localScale.y / 1.2f / speed);
            yield return new WaitForSeconds(0.03f);
        }
    }

    // return back to position and resizes if NOT placed on a skill
    IEnumerator returnToOriginalPos(int speed)
    {
        Vector3 startPos = transform.position;
        Vector3 startSize = transform.localScale;
        yield return new WaitForSeconds(0.03f);
        isMoving = true;
        for (int i = 0; i < speed; i++)
        {
            transform.position += new Vector3((savedPos.x - startPos.x) / speed, (savedPos.y - startPos.y) / speed);
            transform.localScale += new Vector3((savedScale.x - startSize.x) / speed, (savedScale.y - startSize.y) / speed);
            yield return new WaitForSeconds(0.03f);
        }
        canBePickedUp = true;
        isMoving = false;
    }
}
