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