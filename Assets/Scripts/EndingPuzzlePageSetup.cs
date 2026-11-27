using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EndingPuzzlePageSetup : MonoBehaviour
{
    [SerializeField] private PuzzleManager puzzleManager;
    [SerializeField] private EndingPanelsController endingPanelsController;
    [SerializeField] private TMP_Text puzzleTitle;
    [SerializeField] private GameObject playerVotesPanel;
    [SerializeField] private GameObject[] votingResultPrefabs = new GameObject[7];
    [SerializeField] private TMP_Text[] playerVotingTotals = new TMP_Text[6];
    [SerializeField] private Image[] playerImages = new Image[6];
    [SerializeField] private float baseFontSize = 100f;
    [SerializeField] private float fontSizeReductionPerCharacter = 10f;
    [SerializeField] private float minimumFontSize = 50f;
    [SerializeField] private float playerNameFontSize = 35f;

    [SerializeField] private string assignedPuzzleCode;
    private PuzzleData assignedPuzzle;

    private readonly string[] numerals =
    {
        "n", "I", "II", "III", "IV", "V",
        "VI", "VII", "VIII", "IX", "X",
        "XI", "XII", "XIII", "XIV", "XV",
        "XVI", "XVII", "XVIII", "XIX", "XX",
        "XXI", "XXII", "XXIII", "XXIV", "XXV",
        "XXVI", "XXVII", "XXVIII", "XXIX", "XXX"
    };

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        LoadAssignedPuzzle();
    }

    public void SetPuzzleResults()
    {
        if (assignedPuzzle == null && !LoadAssignedPuzzle())
        {
            return;
        }

        int[][] playerVotes =
        {
            assignedPuzzle.P1VotingResults,
            assignedPuzzle.P2VotingResults,
            assignedPuzzle.P3VotingResults,
            assignedPuzzle.P4VotingResults,
            assignedPuzzle.P5VotingResults,
            assignedPuzzle.P6VotingResults
        };

        int[] votesReceived = new int[playerVotes.Length];
        for (int voterIndex = 0; voterIndex < playerVotes.Length; voterIndex++)
        {
            if (playerVotes[voterIndex] == null)
            {
                continue;
            }

            int playerCount = Mathf.Min(playerVotes[voterIndex].Length, votesReceived.Length);
            for (int playerIndex = 0; playerIndex < playerCount; playerIndex++)
            {
                if (playerVotes[voterIndex][playerIndex] != 0)
                {
                    votesReceived[playerIndex]++;
                }
            }
        }

        for (int playerIndex = 0; playerIndex < playerVotes.Length; playerIndex++)
        {
            int voteCount = CountVotes(playerVotes[playerIndex]);
            SetPlayerTotal(playerIndex, ToRomanNumeral(votesReceived[playerIndex]));

            int prefabIndex = voteCount;
            if (votingResultPrefabs == null || prefabIndex >= votingResultPrefabs.Length ||
                votingResultPrefabs[prefabIndex] == null)
            {
                Debug.LogWarning("No voting result prefab is assigned for " + voteCount + " votes.", this);
                continue;
            }

            GameObject result = Instantiate(votingResultPrefabs[prefabIndex], playerVotesPanel.transform);
            SetPlayerName(result, playerIndex);
            SetResultImages(result, playerIndex, playerVotes[playerIndex]);
        }

    }

    private bool LoadAssignedPuzzle()
    {

        if (!puzzleManager.GetPuzzle(assignedPuzzleCode, out PuzzleData puzzle) || puzzle == null)
        {
            Debug.LogError("Could not find puzzle with code: " + assignedPuzzleCode, this);
            return false;
        }

        assignedPuzzle = puzzle;

        if (puzzleTitle != null)
        {
            puzzleTitle.text = assignedPuzzle.puzzleName;
        }

        return true;
    }

    private void SetPlayerTotal(int playerIndex, string totalText)
    {
   
        TMP_Text total = playerVotingTotals[playerIndex];
        total.text = totalText;
        total.fontSize = Mathf.Max(
            minimumFontSize,
            baseFontSize - Mathf.Max(0, totalText.Length - 1) * fontSizeReductionPerCharacter);
    }

    private void SetPlayerName(GameObject result, int playerIndex)
    {
       
        TMP_Text playerName = result.transform.GetChild(0).GetComponent<TMP_Text>();
       
        playerName.text = assignedPuzzle.votingOptions[playerIndex];
        playerName.fontSize = playerNameFontSize;
        
    }

    private void SetResultImages(GameObject result, int voterIndex, int[] votes)
    {
        if (result.transform.childCount > 1 && playerImages != null &&
            voterIndex >= 0 && voterIndex < playerImages.Length && playerImages[voterIndex] != null)
        {
            Image voterImage = result.transform.GetChild(1).GetComponent<Image>();
            if (voterImage != null)
            {
                voterImage.sprite = playerImages[voterIndex].sprite;
                voterImage.color = playerImages[voterIndex].color;
            }
        }

        if (result.transform.childCount <= 2 || votes == null)
        {
            return;
        }

        Transform votedPlayersPanel = result.transform.GetChild(2);
        List<Image> resultImages = new List<Image>();
        foreach (Image image in votedPlayersPanel.GetComponentsInChildren<Image>(true))
        {
            if (image.transform != votedPlayersPanel &&
                image.gameObject.name.StartsWith("PlayerImage", StringComparison.Ordinal))
            {
                resultImages.Add(image);
            }
        }

        int resultImageIndex = 0;
        for (int playerImageIndex = 0; playerImageIndex < votes.Length; playerImageIndex++)
        {
            if (votes[playerImageIndex] == 0 || resultImageIndex >= resultImages.Count ||
                playerImages == null || playerImageIndex >= playerImages.Length ||
                playerImages[playerImageIndex] == null)
            {
                continue;
            }

            resultImages[resultImageIndex].sprite = playerImages[playerImageIndex].sprite;
            resultImages[resultImageIndex].color = playerImages[playerImageIndex].color;
            resultImageIndex++;
        }
    }

    private static int CountVotes(int[] votes)
    {
        if (votes == null)
        {
            return 0;
        }

        int count = 0;
        foreach (int vote in votes)
        {
            if (vote != 0)
            {
                count++;
            }
        }

        return count;
    }

    private string ToRomanNumeral(int number)
    {
        return number >= 0 && number < numerals.Length ? numerals[number] : number.ToString();
    }
}
