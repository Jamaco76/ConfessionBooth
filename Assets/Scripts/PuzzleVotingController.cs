using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class PuzzleVotingController : MonoBehaviour
{
    [SerializeField] private GameObject playerPanel;
    [SerializeField] private PuzzlePageController puzzlePage;
    [SerializeField] private PuzzleManager puzzleManager;

    [SerializeField] private GameObject[] VotingImages;
    [SerializeField] private GameObject[] VotingHighlightNames;
    [SerializeField] private GameObject[] VotingIdicators;
    [SerializeField] private bool[] VotingResults;
    [SerializeField] private TMP_Text VotingMessage;
    [SerializeField] private GameObject ConfirmButton;

    [SerializeField] private PlayerVotingTotalTracker playerVotingTotalTracker;
  

    private void Start()
    {
        AddPointerHandlers();
        SetAllObjectsActive(VotingHighlightNames, false);
        SetAllObjectsActive(VotingIdicators, false);

        int indicatorCount = VotingIdicators == null ? 0 : VotingIdicators.Length;
        if (VotingResults == null || VotingResults.Length != indicatorCount)
        {
            VotingResults = new bool[indicatorCount];
        }

    }

    public void SetVotingResults()
    {
        PlayerPuzzleController playerPuzzleController = GetComponentInParent<PlayerPuzzleController>();
        playerPanel = playerPuzzleController.gameObject;
        playerVotingTotalTracker = playerPanel.GetComponentInChildren<PlayerVotingTotalTracker>(true);
        puzzleManager = FindFirstObjectByType<PuzzleManager>();

        int indicatorCount = VotingIdicators == null ? 0 : VotingIdicators.Length;

        for (int i = 0; i < indicatorCount; i++)
        {
            VotingResults[i] = VotingIdicators[i] != null && VotingIdicators[i].activeSelf;
        }

        DisablePointerHandlers();
        VotingMessage.gameObject.SetActive(true);
        ConfirmButton.SetActive(false);
        playerVotingTotalTracker.UpdateTotals();

        puzzleManager.GetPuzzle(puzzlePage.GetPuzzleCode(), out PuzzleData puzzleData);
        
        switch (playerPuzzleController.gameObject.name)
        {
            case "P1_PlayerPanel":
                for (int i = 0; i < VotingResults.Length; i++)
                {
                    puzzleData.P1VotingResults[i] = VotingResults[i] ? 1 : 0;
                }
                    break;
            case "P2_PlayerPanel":
                for (int i = 0; i < VotingResults.Length; i++)
                {
                    puzzleData.P2VotingResults[i] = VotingResults[i] ? 1 : 0;
                }
                break;
            case "P3_PlayerPanel":
                for (int i = 0; i < VotingResults.Length; i++)
                {
                    puzzleData.P3VotingResults[i] = VotingResults[i] ? 1 : 0;
                }
                break;
            case "P4_PlayerPanel":
                for (int i = 0; i < VotingResults.Length; i++)
                {
                    puzzleData.P4VotingResults[i] = VotingResults[i] ? 1 : 0;
                }
                break;
            case "P5_PlayerPanel":
                for (int i = 0; i < VotingResults.Length; i++)
                {
                    puzzleData.P5VotingResults[i] = VotingResults[i] ? 1 : 0;
                }
                break;
            case "P6_PlayerPanel":
                for (int i = 0; i < VotingResults.Length; i++)
                {
                    puzzleData.P6VotingResults[i] = VotingResults[i] ? 1 : 0;
                }
                break;
        }

        puzzleManager.CompilePuzzleVotes();
    }

    private void AddPointerHandlers()
    {
        for (int i = 0; i < VotingImages.Length; i++)
        {
            if (VotingImages[i] == null)
            {
                continue;
            }

            VotingImagePointerHandler handler = VotingImages[i].GetComponent<VotingImagePointerHandler>();
            if (handler == null)
            {
                handler = VotingImages[i].AddComponent<VotingImagePointerHandler>();
            }

            handler.Initialize(this, i);
        }
    }

    //disabe pointer handlers when voting is completed
    private void DisablePointerHandlers()
    {
        for (int i = 0; i < VotingImages.Length; i++)
        {
            if (VotingImages[i] == null)
            {
                continue;
            }
            VotingImagePointerHandler handler = VotingImages[i].GetComponent<VotingImagePointerHandler>();
            if (handler != null)
            {
                Destroy(handler);
            }
        }
    }

    private void OnVotingImagePointerEnter(int index)
    {
        SetActive(VotingHighlightNames, index, true);
    }

    private void OnVotingImagePointerExit(int index)
    {
        SetActive(VotingHighlightNames, index, false);
    }

    private void OnVotingImageClicked(int index)
    {
        
        SetActive(VotingIdicators, index, !VotingIdicators[index].activeSelf);
    }

    private static void SetAllObjectsActive(GameObject[] objects, bool isActive)
    { 
        foreach (GameObject currentObject in objects)
        {
            if (currentObject != null)
            {
                currentObject.SetActive(isActive);
            }
        }
    }

    private static void SetActive(GameObject[] objects, int index, bool isActive)
    {
        if (objects != null && index >= 0 && index < objects.Length && objects[index] != null)
        {
            objects[index].SetActive(isActive);
        }
    }

    public bool[] getVotes()
    {
        return VotingResults;
    }

    private sealed class VotingImagePointerHandler : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        private PuzzleVotingController controller;
        private int index;

        public void Initialize(PuzzleVotingController votingController, int imageIndex)
        {
            controller = votingController;
            index = imageIndex;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            controller.OnVotingImagePointerEnter(index);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            controller.OnVotingImagePointerExit(index);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            controller.OnVotingImageClicked(index);
        }
    }
}
