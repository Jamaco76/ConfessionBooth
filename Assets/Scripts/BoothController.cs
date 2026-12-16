using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class BoothController : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private TMP_InputField codeInput;
    [SerializeField] private GameObject inputPanel;
    [SerializeField] private GameObject endTotalsPanel;
    [SerializeField] private TMP_Text errorText;

    [Header("Player Panels")]
    [SerializeField] private GameObject[] playerPanels = new GameObject[6];

    private string[] playerPasswords = new string[6] { "SORCIER", "MUSTARDE", "MUSIQUE", "BLEUET", "CELINE", "GATEAU" };

    [SerializeField] private EndingPanelsController endingPanelsController;

    private void Start()
    {
        CloseBook();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return))
        {

            SubmitCode();
            codeInput.text = string.Empty;
        }
        
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            CloseBook();
        }

        if(Input.GetKeyDown(KeyCode.Tab) || Input.GetKeyDown(KeyCode.B))
        {
            endingPanelsController.gameObject.SetActive(false);
        }
    }


    public void SubmitCode()
    {
        string code = codeInput.text.Trim().ToUpperInvariant();
        bool CodeMatches = false;
        int index = 0;

        if (code.Equals("ENDINGTHEGAME"))
        {
            endingPanelsController.SetVotingPanels();
            endingPanelsController.gameObject.SetActive(true);
            return;
        }


        for(int i = 0; i < playerPasswords.Length; i++)
        {
            if (code.Equals(playerPasswords[i]))
            {
                CodeMatches = true;
                index = i;
                break;
            }
           
        }

        if(CodeMatches == false)
        {
            HidePlayerPanels();
            errorText.text = "You dare lie to me child? please tell me the truth of who you are.";
            return;
        }

        if (playerPanels[index] == null)
        {
            errorText.text = "This player panel has not been assigned.";
            return;
        }

        HidePlayerPanels();
        inputPanel.SetActive(false);
        errorText.text = string.Empty;
        playerPanels[index].SetActive(true);
    }

    public void CloseBook()
    {
        HidePlayerPanels();

        if (inputPanel != null)
        {
            inputPanel.SetActive(true);
        }

        if (codeInput != null)
        {
            codeInput.text = string.Empty;
            codeInput.ActivateInputField();
        }

        if (errorText != null)
        {
            errorText.text = string.Empty;
        }
    }

    private void HidePlayerPanels()
    {
        foreach (GameObject panel in playerPanels)
        {
            if (panel != null)
            {
                panel.SetActive(false);
            }
        }
    }
}

