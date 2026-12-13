using UnityEngine;
using TMPro;

public class PaychecckCount : MonoBehaviour
{
    public Player player;
    public TMP_Text moneyText;
    private void Update()
    {
        moneyText.text = "Money:$" + player.money + "\nCra(n/c)k lvl:" + player.crankLevel;
    }
}
