using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CardController : MonoBehaviour
{
    public string cardValue;

    public Button button;
    public TMP_Text cardText;

    private bool isOpen = false;
    private bool isMatched = false;

    private MemoryGameManager gameManager;

    public void Init(string value, MemoryGameManager manager)
    {
        cardValue = value;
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
        cardText.text = cardValue;
        StartCoroutine(PopAnimation());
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
        cardText.text = cardValue;
        button.interactable = false;
        StartCoroutine(PopAnimation());
    }

    private IEnumerator PopAnimation()
    {
        transform.localScale = Vector3.one * 1.15f;
        yield return new WaitForSeconds(0.1f);
        transform.localScale = Vector3.one;
    }
}