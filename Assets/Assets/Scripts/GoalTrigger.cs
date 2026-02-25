using UnityEngine;

public class GoalTrigger : MonoBehaviour
{
    public enum ScoringPlayer { Player1, Player2 }
    public ScoringPlayer scoringPlayer = ScoringPlayer.Player1;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Puck")) return;
        if (GameManager.Instance == null) return;

        int playerNumber = (scoringPlayer == ScoringPlayer.Player1) ? 1 : 2;
        GameManager.Instance.RegisterGoal(playerNumber);
    }
}
