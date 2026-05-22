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
    public GameObject resultPanel;
    public GameObject restartButton;

    [Header("Game Settings")]
    public float gameTime = 60f;

    private string[] cardValues = { "A", "B", "C", "D", "E", "F", "G", "H" };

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

        resultPanel.SetActive(false);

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
        List<string> values = new List<string>();

        for (int i = 0; i < cardValues.Length; i++)
        {
            values.Add(cardValues[i]);
            values.Add(cardValues[i]);
        }

        Shuffle(values);

        for (int i = 0; i < values.Count; i++)
        {
            GameObject cardObject = Instantiate(cardPrefab, cardsPanel);
            CardController card = cardObject.GetComponent<CardController>();
            card.Init(values[i], this);
        }
    }

    private void Shuffle(List<string> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int randomIndex = Random.Range(i, list.Count);

            string temp = list[i];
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

        if (firstCard.cardValue == secondCard.cardValue)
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
        resultText.text = "YOU WIN!";
        resultText.color = new Color32(80, 255, 80, 255);

        resultPanel.SetActive(true);
    }

    private void LoseGame()
    {
        gameEnded = true;
        resultText.text = "TIME IS OVER!";
        resultText.color = new Color32(255, 70, 70, 255);

        resultPanel.SetActive(true);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToMenu()
    {
        SceneManager.LoadScene("MenuScene");
    }
}