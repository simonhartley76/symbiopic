using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Manages the player's deck, including drawing cards, playing cards, and adding new cards.
/// </summary>
public class DeckManager : MonoBehaviour {
    public List<CardRuntime> deck = new List<CardRuntime>();
    public List<CardRuntime> hand = new List<CardRuntime>();
    public List<CardRuntime> discardPile = new List<CardRuntime>();
    
    public void DrawCards(int count)
    {
        for (int i = 0; i < count && deck.Count > 0; i++)
        {
            CardRuntime card = deck[0];
            deck.RemoveAt(0);
            hand.Add(card);
        }
    }
    
    public void PlayCard(CardRuntime card)
    {
        if (hand.Contains(card))
        {
            hand.Remove(card);
            card.UseCard();
            
            if (card.CanBeUsed())
            {
                discardPile.Add(card);
            }
        }
    }
    
    public void AddCardToDeck(CardSO newCard)
    {
        if (newCard != null)
        {
            CardRuntime cardInstance = new CardRuntime { baseData = newCard };
            deck.Add(cardInstance);
        }
    }
    
    public void ShuffleDeck()
    {
        for (int i = deck.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);
            CardRuntime temp = deck[i];
            deck[i] = deck[randomIndex];
            deck[randomIndex] = temp;
        }
    }
}
