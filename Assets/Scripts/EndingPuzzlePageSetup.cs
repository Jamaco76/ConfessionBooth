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
    [SerializeField] private GameObject[] PlayerVotingPanels = new GameObject[6];
    [SerializeField] private TMP_Text[] playerVotingTotals = new TMP_Text[6];
    [SerializeField] private GameObject[] playerImages = new GameObject[6];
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

    private void Start()
    {
        puzzleManager.GetPuzzle(assignedPuzzleCode, out PuzzleData puzzle);
        assignedPuzzle = puzzle;

    }
    public void loadPanel()
    {
        SetPlayerVoteImages();
    }

    public void SetPlayerVotingTotals()
    {
        for (int i = 0; i < playerVotingTotals.Length; i++)
        {
            int voteTotal = assignedPuzzle.finalVotingResults[i];
            playerVotingTotals[i].text = ToRomanNumeral(voteTotal);
            float adjustedFontSize = Mathf.Max(baseFontSize - (voteTotal * fontSizeReductionPerCharacter), minimumFontSize);
            playerVotingTotals[i].fontSize = adjustedFontSize;   
        }
    }

    public void SetPlayerVoteImages()
    {
        for (int i = 0; i < PlayerVotingPanels.Length; i++)
        {
           for(int j = 0; j < playerImages.Length; j++)
            {
                if(assignedPuzzle.P1VotingResults[i] == 1)
                {
                    Instantiate(playerImages[j], PlayerVotingPanels[i].transform);
                }      
            }
        }
    }

    public void SetPuzzleTitle()
    {
        puzzleTitle.text = assignedPuzzle.puzzleName;
    }


    private string ToRomanNumeral(int number)
    {
        return number >= 0 && number < numerals.Length ? numerals[number] : number.ToString();
    }
}
