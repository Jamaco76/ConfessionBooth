using System.Collections.Generic;
using UnityEngine;

public class PuzzleManager : MonoBehaviour
{
    [SerializeField] private List<PuzzleData> allPuzzles;
    private Dictionary<string, PuzzleData> puzzleLookup = new();

    void Awake()
    {
        foreach (var puzzle in allPuzzles)
            puzzleLookup[puzzle.code.ToUpper()] = puzzle;
        ResetPuzzleVotes();
    }

    public bool GetPuzzle(string inputCode, out PuzzleData puzzle)
    {
        return puzzleLookup.TryGetValue(inputCode.Trim().ToUpper(), out puzzle);
    }

    public List<PuzzleData> GetAllPuzzles()
    {
        return allPuzzles;
    }
    public void CompilePuzzleVotes()
    {
        for(int i = 0; i < allPuzzles.Count; i++)
        {
            PuzzleData puzzle = allPuzzles[i];
            for (int j = 0; j < 6; j++)
            {
                puzzle.finalVotingResults[j] = 0;
                puzzle.finalVotingResults[j] = puzzle.P1VotingResults[j] + puzzle.P2VotingResults[j] + puzzle.P3VotingResults[j] + puzzle.P4VotingResults[j] + puzzle.P5VotingResults[j] + puzzle.P6VotingResults[j];
            }
        }
    }

    public void ResetPuzzleVotes()
    {
        foreach (var puzzle in allPuzzles)
        {
            puzzle.P1VotingResults = new int[6];
            puzzle.P2VotingResults = new int[6];
            puzzle.P3VotingResults = new int[6];
            puzzle.P4VotingResults = new int[6];
            puzzle.P5VotingResults = new int[6];
            puzzle.P6VotingResults = new int[6];
        }
    }
}