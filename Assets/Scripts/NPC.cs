using UnityEngine;
using System.Collections;

public class NPC : Player
{
    // Clean movement state for NPCs only
    public bool NPCIsMoving => currentMovement != Vector3.zero;

    protected override void OnEnable()
    {
        base.OnEnable();
        EventManager.Instance.Subscribe("GirlSinging", OnGirlSinging);
    }

    private void OnDisable()
    {
        EventManager.Instance.Unsubscribe("GirlSinging", OnGirlSinging);
    }

    private void OnGirlSinging(object message)
    {
        StopAllCoroutines();
        StartCoroutine(MoveForSeconds((float)message));
    }

    IEnumerator MoveForSeconds(float seconds)
    {
        float startDelay = Random.Range(0f, 1f);
        float stopDelay = Random.Range(0f, 1f);

        yield return new WaitForSeconds(startDelay);

        float moveDuration = seconds - 1.2f - stopDelay;

        if (moveDuration > 0f)
        {
            playerAnimator.SetBool("running", true);
            currentMovement = transform.forward;

            yield return new WaitForSeconds(moveDuration);
        }

        playerAnimator.SetBool("running", false);
        currentMovement = Vector3.zero;

        yield return new WaitForSeconds(1.2f + stopDelay);
    }
}
