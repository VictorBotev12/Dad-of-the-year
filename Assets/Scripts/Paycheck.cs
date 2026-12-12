using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
//The amount of hours spent on something so easy should be illegal. 
// I even tried checking with playerinput somehow. 
// For future me, remember the no1 rule in programming - IF IT WORKS DO NOT TOUCH IT NO MATTER WHAT!!!!
//IT WAS BECAUSE I USED BOX COLLIDER INSTEAD OF BOX COLLIDER2D?!?!?!
//This is hell.
[System.Serializable]
public class Paycheck : MonoBehaviour
{
    private bool isCollected = false;
    public Image uncollectedSprite;
    public Image collectedSprite;
    public Image currentSprite;
    public Player player;
    public bool isColliding;

    void Start(){
        currentSprite = uncollectedSprite;
    }

    void Update()
    {
        if(isColliding && (!isCollected))
        {
            CollectPaycheck();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(!(collision.GetComponentInParent<Player>() == null)){
            isColliding = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if(!(collision.GetComponentInParent<Player>() == null)){
            isColliding = false;
        }
    }
    
    public void CollectPaycheck(){
        currentSprite = collectedSprite;
        isCollected = true;
        player.recieveMoney();
    }
}
