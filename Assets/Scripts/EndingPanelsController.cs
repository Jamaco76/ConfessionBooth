using System.Collections.Generic;
using UnityEngine;

public class EndingPanelsController : MonoBehaviour
{
    [SerializeField] private BoothController boothController;
    private readonly List<GameObject> panels = new List<GameObject>();
    private int visiblePanelIndex = 0;
    private List<EndingPuzzlePageSetup> endingPuzzlePageSetups;
    
    private void Start()
    {
        endingPuzzlePageSetups = boothController.GetEndingPuzzlePageSetup();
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

    private void ShowPreviousPanel()
    {
        if (visiblePanelIndex > 0)
        {
            endingPuzzlePageSetups[visiblePanelIndex].gameObject.SetActive(false);
            endingPuzzlePageSetups[visiblePanelIndex - 1].gameObject.SetActive(true);
            visiblePanelIndex--;
        }

    }
    private void ShowNextPanel()
    {
        if (visiblePanelIndex < endingPuzzlePageSetups.Count - 1)
        {
            endingPuzzlePageSetups[visiblePanelIndex].gameObject.SetActive(false);
            endingPuzzlePageSetups[visiblePanelIndex + 1].gameObject.SetActive(true);
            visiblePanelIndex++;
        }
    }

}
