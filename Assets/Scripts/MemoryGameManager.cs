using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MemoryGameManager : MonoBehaviour
{
    [Header("Cards")]
    public GameObject cardPrefab;
    public Transform cardsPanel;

    [Header("UI")]
    public TMP_Text timerText;
    public TMP_Text resultText;
    public GameObject restartButton;

    [Header("Game Settings")]
    public float gameTime = 60f;

    private float currentTime;
    private bool gameEnded = false;

    private CardController firstCard;
    private CardController secondCard;

    private int pairsFound = 0;
    private int totalPairs = 8;

    private bool canClick = true;

    void Start()
    {
        currentTime = gameTime;

        resultText.gameObject.SetActive(false);
        restartButton.SetActive(false);

        CreateCards();
    }

    void Update()
    {
        if (gameEnded)
            return;

        currentTime -= Time.deltaTime;

        if (currentTime <= 0)
        {
            currentTime = 0;
            LoseGame();
        }

        timerText.text = "Time: " + Mathf.CeilToInt(currentTime) + " s";
    }

    private void CreateCards()
    {
        List<int> ids = new List<int>();

        for (int i = 1; i <= totalPairs; i++)
        {
            ids.Add(i);
            ids.Add(i);
        }

        Shuffle(ids);

        for (int i = 0; i < ids.Count; i++)
        {
            GameObject cardObject = Instantiate(cardPrefab, cardsPanel);
            CardController card = cardObject.GetComponent<CardController>();
            card.Init(ids[i], this);
        }
    }

    private void Shuffle(List<int> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int randomIndex = Random.Range(i, list.Count);

            int temp = list[i];
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }

    public void CardSelected(CardController card)
    {
        if (!canClick || gameEnded)
            return;

        card.OpenCard();

        if (firstCard == null)
        {
            firstCard = card;
            return;
        }

        secondCard = card;
        StartCoroutine(CheckCards());
    }

    private IEnumerator CheckCards()
    {
        canClick = false;

        yield return new WaitForSeconds(0.7f);

        if (firstCard.cardId == secondCard.cardId)
        {
            firstCard.SetMatched();
            secondCard.SetMatched();

            pairsFound++;

            if (pairsFound >= totalPairs)
            {
                WinGame();
            }
        }
        else
        {
            firstCard.CloseCard();
            secondCard.CloseCard();
        }

        firstCard = null;
        secondCard = null;

        canClick = true;
    }

    private void WinGame()
    {
        gameEnded = true;
        resultText.text = "You Win!";
        resultText.gameObject.SetActive(true);
        restartButton.SetActive(true);
    }

    private void LoseGame()
    {
        gameEnded = true;
        resultText.text = "Time is over!";
        resultText.gameObject.SetActive(true);
        restartButton.SetActive(true);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}