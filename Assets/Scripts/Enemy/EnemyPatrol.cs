using UnityEngine;
using System.Collections;

// RE Siase Student Number: 222052986
// Game Mechanic: Enemy patrols between two points and flips direction
public class EnemyPatrol : MonoBehaviour
{
    public Transform pointA;     // assign PatrolPointA in Inspector
    public Transform pointB;     // assign PatrolPointB in Inspector
    public float moveSpeed = 2f;

    private Transform currentTarget;
    private Animator animator;
    private SpriteRenderer sr;

    private void Start()
    {
        currentTarget = pointB;               // start moving towards point B
        animator = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();  // for hit flash effect
    }

    private void Update()
    {
        // don't move while playing the hit animation
        if (animator.GetCurrentAnimatorStateInfo(0).IsName("Enemy_Hit")) return;

        // move towards current target
        transform.position = Vector2.MoveTowards(
            transform.position,
            currentTarget.position,
            moveSpeed * Time.deltaTime
        );

        // flip sprite based on direction
        if (currentTarget == pointB)
            transform.localScale = new Vector3(1, 1, 1);
        else
            transform.localScale = new Vector3(-1, 1, 1);

        // switch target when close enough
        if (Vector2.Distance(transform.position, currentTarget.position) < 0.1f)
            currentTarget = (currentTarget == pointB) ? pointA : pointB;
    }

    // called from EnemyDamage when player is hit
    public void FlashHit()
    {
        StartCoroutine(HitFlash());
    }

    private IEnumerator HitFlash()
    {
        // flash red 3 times over 1 second
        for (int i = 0; i < 3; i++)
        {
            sr.color = new Color(1f, 0.2f, 0.2f, 0.5f);   // red transparent
            yield return new WaitForSeconds(0.15f);
            sr.color = Color.white;                       // back to normal
            yield return new WaitForSeconds(0.15f);
        }
    }
}