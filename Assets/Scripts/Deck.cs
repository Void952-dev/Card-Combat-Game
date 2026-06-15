using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Deck
{
    public List<CardData> cardDatas = new List<CardData>();

    public void Create()
    {

        // fisrt creat a list of cardddata for the pack
        List<CardData> cardDataInOrder = new List<CardData>();
        foreach (CardData cardData in GameController.instance.cards)
        {
            for (int i = 0; i < cardData.numberInDeck; i++)
                cardDataInOrder.Add(cardData);
        }

        // then randomize the order
        while (cardDataInOrder.Count > 0)
        {
            int randomIndex = Random.Range(0, cardDataInOrder.Count);
            cardDatas.Add(cardDataInOrder[randomIndex]);
            cardDataInOrder.RemoveAt(randomIndex);
        }

    }


   private CardData RandomCard()
{
    if (cardDatas.Count == 0)
        Create();

    if (cardDatas.Count > 0)
    {
        CardData result = cardDatas[0];
        cardDatas.RemoveAt(0);
        return result;
    }
    else
    {
        Debug.LogError("No cards left in the deck!");
        return null;
    }
}

    private Card createNewCard(Vector3 position, string animName)
{
    GameObject newCard = GameObject.Instantiate(GameController.instance.cardPrefab,
                                                GameController.instance.canvas.gameObject.transform);

        newCard.transform.position = position;

    Card card = newCard.GetComponent<Card>();
    if (card)
    {
        card.cardData = RandomCard();
        card.Initialise();

        Animator animator = newCard.GetComponentInChildren<Animator>();
        if (animator)
        {
            if (animator.runtimeAnimatorController != null)
            {
                    // Check if the specified animation state exists
                if (animator.HasState(0, Animator.StringToHash(animName)))
                {
                    animator.CrossFade(Animator.StringToHash(animName), 0);
                }
                else
                {
                    Debug.LogError("Animation state '" + animName + "' not found in Animator Controller.");
                }
            }
            else
            {
                Debug.LogError("Animator Controller is not assigned to the Animator component.");
            }
        }
        else
        {
            Debug.LogError("No Animator found!");
        }

        return card;
    }
    else
    {
        Debug.LogError("No card component found");
        return null;
    }
}

    internal void DealCard(Hand hand)
    { 
        for (int h = 0; h<3; h++) 
        {
            if (hand.cards[h] == null)
            {
                if (hand.isPlayer)
                {
                    GameController.instance.player.PlayDealSound();
                }
                else
                {
                    GameController.instance.enemy.PlayDealSound();
                }
                hand.cards[h] = createNewCard(hand.positions[h].position, hand.animNames[h]);
                return;
            }
        }
    }


}
