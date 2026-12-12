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
    public Sprite uncollectedSprite;
    public Sprite collectedSprite;
    public SpriteRenderer currentSprite;
    public Player player;
    public bool isColliding;

    void Start(){
        currentSprite.sprite = uncollectedSprite;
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
        currentSprite.sprite = collectedSprite;
        isCollected = true;
        player.RecievePaycheck();
    }
}
