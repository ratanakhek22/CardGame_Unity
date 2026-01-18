using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class HandManager : MonoBehaviour
{
    public GameObject card;
    public BoardManger boardManger;

    // Hand positioning settings
    public float handCenterPosX = 0f;
    public float handTopPosY = -3f;
    public float maxHandWidth = 10f;

    private List<GameObject> hand = new();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.upArrowKey.wasPressedThisFrame)
        {
            if (card != null)
            {
                GameObject newCard = Instantiate(card);
                hand.Add(newCard);
                PositionCardsInHand();
            }
        }
    }

    void PositionCardsInHand()
    {
        SpriteRenderer sr = hand[0].GetComponent<SpriteRenderer>();
        float cardWidth = sr.bounds.size.x;

        float handWidth = Math.Min(cardWidth * hand.Count, maxHandWidth);
        float initXPos = handCenterPosX - (handWidth / 2);

        if (handWidth == maxHandWidth)
        {
            cardWidth = maxHandWidth / hand.Count;
        }

        for (int i = 0; i < hand.Count; i++)
        {
            // Center the hand by offsetting based on total cards
            float xPos = initXPos + (i * cardWidth);

            hand[i].transform.position = new Vector3(xPos, handTopPosY, 0);
        }
    }
}