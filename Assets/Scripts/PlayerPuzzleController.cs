using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class PlayerPuzzleController : MonoBehaviour
{
    [SerializeField] private GameObject inputPanel;
    [SerializeField] private TMP_InputField codeInput;
    [SerializeField] private Button submitButton;
    [SerializeField] private Button exitButton;
    [SerializeField] private GameObject PuzzlePagePrefab;
    [SerializeField] private GameObject NotesPrefab;
    [SerializeField] private GameObject blankpanelPrefab;
    [SerializeField] private PuzzleManager puzzleManager;
    [SerializeField] private Transform LeftParent;
    [SerializeField] private Transform RightParent;

    [SerializeField] private GameObject wrongCode;
    [SerializeField] private GameObject validCode;
    [SerializeField] private GameObject alreadyEntred;

    private int pageCreated = 0;
    private string[] Numerials = new string[90]
    { "I", "II", "III", "IV", "V", 
        "VI", "VII", "VIII", "IX", "X", 
            "XI", "XII", "XIII", "XIV", "XV",
                "XVI", "XVII", "XVIII", "XIX", "XX",
                    "XXI", "XXII", "XXIII", "XXIV", "XXV",
                        "XXVI", "XXVII", "XXVIII", "XXIX", "XXX", 
                           "XXXI", "XXXII", "XXXIII", "XXXIV", "XXXV",
                                "XXXVI", "XXXVII", "XXXVIII", "XXXIX", "XL",
                                    "XLI", "XLII", "XLIII", "XLIV", "XLV",
                                         "XLVI", "XLVII", "XLVIII", "XLIX", "L",
                                          "LI", "LII", "LIII", "LIV", "LV",
                                              "LVI", "LVII", "LVIII", "LIX", "LX",
                                                   "LXI", "LXII", "LXIII", "LXIV", "LXV",
                                                     "LXVI", "LXVII", "LXVIII", "LXIX", "LXX",
                                                          "LXXI", "LXXII", "LXXIII", "LXXIV", "LXXV",
                                                              "LXXVI","LXXVII", "LXXVIII", "LXXIX", "LXXX",
                                                                  "LXXXI", "LXXXII", "LXXXIII", "LXXXIV", "LXXXV",
                                                                      "LXXXVI", "LXXXVII", "LXXXVIII", "LXXXIX", "XC"
    };
    private List<string> puzzlesEntered = new List<string>();

    public void CreateNewPuzzlePanel(PuzzleData puzzle)
    {
        if (pageCreated == 0)
        {
            if (LeftParent.childCount > 0)
            {
                Destroy(LeftParent.GetChild(0).gameObject);
            }

            if (RightParent.childCount > 0)
            {
                Destroy(RightParent.GetChild(0).gameObject);
            }
        }

        GameObject leftPanel = Instantiate(PuzzlePagePrefab, LeftParent);
        PuzzlePageController leftPage = leftPanel.GetComponent<PuzzlePageController>();
        leftPage.SetPuzzleIntroText(puzzle.introPrompt);
        leftPage.SetPageNumber("-=- " + Numerials[pageCreated] + " -=-");
        leftPage.SetPuzzleCode(puzzle.code);
        leftPage.SetVotingResultText(puzzle.votingPrompts[Random.Range(0, puzzle.votingPrompts.Length-1)]);
        leftPage.SetTitle(puzzle.puzzleName);
        leftPage.SetPuzzleCodeText(puzzle.code);

        GameObject rightPanel = Instantiate(NotesPrefab, RightParent);
        PuzzlePageController rightPage = rightPanel.GetComponent<PuzzlePageController>();
        rightPage.SetPageNumber("-=- " + Numerials[pageCreated + 1] + " -=-");

        pageCreated += 2;
    }

    public void CheckCode()
    {
        string code = codeInput.text.Trim().ToUpperInvariant();

        for(int i = 0; i < puzzlesEntered.Count; i++)
        {
            if (code.Equals(puzzlesEntered[i]))
            {
                Debug.Log("Puzzle already entered");

                alreadyEntred.SetActive(true);
                alreadyEntred.GetComponent<Image>().CrossFadeAlpha(0f, 0.5f, true);
                StartCoroutine(Wait(3));
               

                return;
            }
        }

        for (int i = 0; i < puzzleManager.GetAllPuzzles().Count; i++)
        {
            if (code.Equals(puzzleManager.GetAllPuzzles()[i].code.ToUpperInvariant()))
            {
                CreateNewPuzzlePanel(puzzleManager.GetAllPuzzles()[i]);
                puzzlesEntered.Add(puzzleManager.GetAllPuzzles()[i].code);

                validCode.SetActive(true);
                validCode.GetComponent<Image>().CrossFadeAlpha(0f, 0.5f, true);
                StartCoroutine(Wait(2));
               

                return;
            }
            
        }

        wrongCode.SetActive(true);
        wrongCode.GetComponent<Image>().CrossFadeAlpha(0f, 0.5f, true);
        StartCoroutine(Wait(1));
       

        Debug.Log("Puzzle not found");

    }

    public void ClosePlayerPanel()
    {
        this.gameObject.SetActive(false);
        inputPanel.SetActive(true);
    }

    IEnumerator Wait(int proccese)
    {
        yield return new WaitForSeconds(0.5f);

        if(proccese == 1)
        {
            wrongCode.SetActive(false);
            wrongCode.GetComponent<Image>().CrossFadeAlpha(0.5f, 0f, true);
        }
        else if (proccese == 2)
        {
            validCode.SetActive(false);
            validCode.GetComponent<Image>().CrossFadeAlpha(0.5f, 0f, true);
        }
        else if (proccese == 3)
        {
            alreadyEntred.SetActive(false);
            alreadyEntred.GetComponent<Image>().CrossFadeAlpha(0.5f, 0f, true);
        }

    }
}
