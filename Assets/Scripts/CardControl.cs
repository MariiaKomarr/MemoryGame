using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CardController : MonoBehaviour
{
    public int cardId;

    public Button button;
    public TMP_Text cardText;

    private bool isOpen = false;
    private bool isMatched = false;

    private MemoryGameManager gameManager;

    public void Init(int id, MemoryGameManager manager)
    {
        cardId = id;
        gameManager = manager;

        CloseCard();

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(OnCardClicked);
    }

    private void OnCardClicked()
    {
        if (isOpen || isMatched)
            return;

        gameManager.CardSelected(this);
    }

    public void OpenCard()
    {
        isOpen = true;
        cardText.text = cardId.ToString();
    }

    public void CloseCard()
    {
        isOpen = false;
        cardText.text = "?";
    }

    public void SetMatched()
    {
        isMatched = true;
        isOpen = true;
        cardText.text = cardId.ToString();
        button.interactable = false;
    }
}