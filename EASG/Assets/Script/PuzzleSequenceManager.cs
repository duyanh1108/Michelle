using System.Collections.Generic;
using UnityEngine;

public class PuzzleSequenceManager : MonoBehaviour
{
    public static PuzzleSequenceManager Instance;

    [Header("Puzzle Settings")]
    [SerializeField] private int[] correctOrder = { 1, 2, 0 }; // Order to activate statues
    private List<int> inputSequence = new();

    [Header("References")]
    [SerializeField] private StatuePuzzleInteract[] allStatues;
    [SerializeField] private GameObject doorToOpen; // Assign the door object

    private void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void RegisterStatue(int id)
    {
        if (Managers.Player.IsDead()) return;

        inputSequence.Add(id);

        if (inputSequence.Count == correctOrder.Length)
        {
            for (int i = 0; i < correctOrder.Length; i++)
            {
                if (inputSequence[i] != correctOrder[i])
                {
                    Debug.LogWarning("[Puzzle] Incorrect sequence. You feel your breath stop...");
                    Managers.Player.Kill(); // Instantly trigger death
                    return;
                }
            }

            Debug.Log("[Puzzle] Correct sequence! Opening the door...");
            if (doorToOpen != null)
            {
                doorToOpen.SetActive(false); // Disable door or play open animation
            }
        }
    }
}

