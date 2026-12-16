using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EndingPuzzlePageSetup : MonoBehaviour
{
    [SerializeField] private PuzzleData puzzleData;
    [SerializeField] private EndingPanelsController endingPanelsController;
    [SerializeField] private TMP_Text puzzleTitle;
    [SerializeField] private TMP_Text code;
    [SerializeField] private GameObject[] PlayerVotingPanels = new GameObject[6];
    [SerializeField] private TMP_Text[] playerVotingTotals = new TMP_Text[6];
    [SerializeField] private GameObject[] playerImages = new GameObject[6];

    private bool isLoaded = false;

    private readonly string[] numerals =
    {
        "n", "I", "II", "III", "IV", "V",
        "VI", "VII", "VIII", "IX", "X",
        "XI", "XII", "XIII", "XIV", "XV",
        "XVI", "XVII", "XVIII", "XIX", "XX",
        "XXI", "XXII", "XXIII", "XXIV", "XXV",
        "XXVI", "XXVII", "XXVIII", "XXIX", "XXX"
    };

 
    public void loadPanel()
    {
        isLoaded = true;
        puzzleTitle.text = puzzleData.puzzleName.ToUpper();
        code.text = puzzleData.code.ToUpper();
        SetPlayerVoteImages();
    }

    public void SetPlayerVotingTotals()
    {
        SetPlayerVotingTotals(GetPlayerVoteTotals());
    }

    public void SetPlayerVotingTotals(int[] voteTotals)
    {
        if (voteTotals == null || playerVotingTotals == null)
        {
            return;
        }

        int totalCount = Mathf.Min(playerVotingTotals.Length, voteTotals.Length);
        for (int i = 0; i < totalCount; i++)
        {
            if (playerVotingTotals[i] != null)
            {
                playerVotingTotals[i].text = ToRomanNumeral(voteTotals[i]);
            }
        }

        
    }

    public int[] GetPlayerVoteTotals()
    {
        int[] voteTotals = new int[6];
        int[][] playerVotes =
        {
            puzzleData == null ? null : puzzleData.P1VotingResults,
            puzzleData == null ? null : puzzleData.P2VotingResults,
            puzzleData == null ? null : puzzleData.P3VotingResults,
            puzzleData == null ? null : puzzleData.P4VotingResults,
            puzzleData == null ? null : puzzleData.P5VotingResults,
            puzzleData == null ? null : puzzleData.P6VotingResults
        };

        for (int voterIndex = 0; voterIndex < playerVotes.Length; voterIndex++)
        {
            if (playerVotes[voterIndex] == null)
            {
                continue;
            }

            int playerCount = Mathf.Min(playerVotes[voterIndex].Length, voteTotals.Length);
            for (int playerIndex = 0; playerIndex < playerCount; playerIndex++)
            {
                if (playerVotes[voterIndex][playerIndex] != 0)
                {
                    voteTotals[playerIndex]++;
                }
            }
        }

        return voteTotals;
    }

    public void SetPlayerVoteImages()
    {
       
           for(int j = 0; j < playerImages.Length; j++)
            {
                if(puzzleData.P1VotingResults[j] == 1)
                {
                    Instantiate(playerImages[j], PlayerVotingPanels[0].transform);
                }

                if (puzzleData.P2VotingResults[j] == 1)
                {
                    Instantiate(playerImages[j], PlayerVotingPanels[1].transform);
                }

                if (puzzleData.P3VotingResults[j] == 1)
                {
                    Instantiate(playerImages[j], PlayerVotingPanels[2].transform);
                }

                if (puzzleData.P4VotingResults[j] == 1)
                {
                    Instantiate(playerImages[j], PlayerVotingPanels[3].transform);
                }

                if (puzzleData.P5VotingResults[j] == 1)
                {
                    Instantiate(playerImages[j], PlayerVotingPanels[4].transform);
                }

                if (puzzleData.P6VotingResults[j] == 1)
                {
                    Instantiate(playerImages[j], PlayerVotingPanels[5].transform);
                }
            
        }
    }

  
    public bool IsLoaded()
    {
        return isLoaded;
    }

    private string ToRomanNumeral(int number)
    {
        return number >= 0 && number < numerals.Length ? numerals[number] : number.ToString();
    }
}
