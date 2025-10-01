using UnityEngine;

public class StatuePuzzleInteract : MonoBehaviour
{
    public int statueID;
    private bool activated = false;

    public void Operate()
    {
        if (activated) return;
        activated = true;

        PuzzleSequenceManager.Instance.RegisterStatue(statueID);
        Debug.Log($"[Statue] Activated: {statueID}");
    }

    public void ResetState() => activated = false;
}
