using System.Collections.Generic;
using UnityEngine;

public class EndingPanelsController : MonoBehaviour
{
    [SerializeField] private BoothController boothController;
    private readonly List<GameObject> panels = new List<GameObject>();
    private int visiblePanelIndex = 0;
    [SerializeField] private List<EndingPuzzlePageSetup> endingPuzzlePageSetups;
    
    private void Start()
    {
        SetVisiblePanel(0);
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            ShowPreviousPanel();
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            ShowNextPanel();
        }
    }

    public void SetVotingPanels()
    {
        foreach (var setup in endingPuzzlePageSetups)
        {
            if(setup.IsLoaded() == false)
            {
                setup.loadPanel();
            }
        }
        SetVisiblePanel(0);
    }

    private void ShowPreviousPanel()
    {
        if (visiblePanelIndex > 0 )
        {
            SetVisiblePanel(visiblePanelIndex - 1);
        }

    }
    private void ShowNextPanel()
    {
        if (visiblePanelIndex < endingPuzzlePageSetups.Count - 1)
        {
            SetVisiblePanel(visiblePanelIndex + 1);
        }
    }

    private void SetVisiblePanel(int panelIndex)
    {
        if (endingPuzzlePageSetups == null || endingPuzzlePageSetups.Count == 0 ||
            panelIndex < 0 || panelIndex >= endingPuzzlePageSetups.Count)
        {
            return;
        }

        for (int i = 0; i < endingPuzzlePageSetups.Count; i++)
        {
            if (endingPuzzlePageSetups[i] != null)
            {
                endingPuzzlePageSetups[i].gameObject.SetActive(i == panelIndex);
            }
        }

        visiblePanelIndex = panelIndex;
        UpdateCumulativeVotingTotals();
    }

    private void UpdateCumulativeVotingTotals()
    {
        int[] cumulativeTotals = new int[6];

        for (int pageIndex = 0; pageIndex <= visiblePanelIndex; pageIndex++)
        {
            if (endingPuzzlePageSetups[pageIndex] == null)
            {
                continue;
            }

            int[] pageTotals = endingPuzzlePageSetups[pageIndex].GetPlayerVoteTotals();
            int playerCount = Mathf.Min(cumulativeTotals.Length, pageTotals.Length);
            for (int playerIndex = 0; playerIndex < playerCount; playerIndex++)
            {
                cumulativeTotals[playerIndex] += pageTotals[playerIndex];
            }
        }

        EndingPuzzlePageSetup visibleSetup = endingPuzzlePageSetups[visiblePanelIndex];
        if (visibleSetup != null)
        {
            visibleSetup.SetPlayerVotingTotals(cumulativeTotals);
        }
    }

}
