using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Distance : MonoBehaviour
{
    
    public Transform player;
    public Text distanceText;

    private float startingHeight;
    private float highestHeight;

    void Start()
    {
        startingHeight = player.position.y; //Players current height = to player position collects high score
        highestHeight = startingHeight;
    }

    void Update()
    {
        if (player.position.y > highestHeight) // sees if the players current pos is better then there high pos 
        {
            highestHeight = player.position.y;
        }

        float distance = highestHeight - startingHeight;

        distanceText.text = "Distance: " + // translate distance to meters
            Mathf.FloorToInt(distance) + " m";
    }


}
