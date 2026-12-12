using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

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
        //collidesWithPlayer();
        if(isColliding && (!isCollected))
        {
            collectPaycheck();
        }
    }

    public void collidesWithPlayer(Collision collision)
    {
        isColliding = collision.gameObject == player;
    }
    
    public void collectPaycheck(){
        currentSprite = collectedSprite;
        isCollected = true;
    }
}
