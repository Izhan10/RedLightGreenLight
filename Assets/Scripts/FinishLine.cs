using UnityEngine;

public class FinishLine : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") || other.CompareTag("NPC"))
        {
            var playerScript = other.GetComponent<Player>();
            if (playerScript != null)
            {
                playerScript.HasWon = true;
            }

            // Only trigger game win if it's the main player
            if (other.CompareTag("Player"))
            {
                EventManager.Instance.TriggerEvent("PlayerWon");
                Debug.Log("[FinishLine] Player crossed the finish line! Game Won!");
            }
        }
    }
}
