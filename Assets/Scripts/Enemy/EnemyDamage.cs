using UnityEngine;
using System.Collections;

// RE Siase Student Number: 222052986
// Game Mechanic: Enemy deals damage + knockback to player on contact
public class EnemyDamage : MonoBehaviour
{
    public float knockbackForce = 5f;

    private bool onCooldown = false;           // prevents damage spam
    private Animator animator;
    private ParticleSystem gasCloud;

    private void Start()
    {
        animator = GetComponent<Animator>();      // get animator for hit animation
        gasCloud = GetComponent<ParticleSystem>(); // get gas particle effect
    }

    private IEnumerator DamageCooldown()
    {
        onCooldown = true;                        // start cooldown
        yield return new WaitForSeconds(1f);      // wait 1 second
        onCooldown = false;                       // reset cooldown
    }
    void OnTriggerStay2D(Collider2D other)
    {
        HandleContact(other);
    }

    // extracted into one method so both callbacks use same logic
    void HandleContact(Collider2D other)
    {
        if (onCooldown) return;
        if (!other.CompareTag("Player")) return;

        GameManager.Instance.LoseLife();
        animator.SetTrigger("Hit");

        if (gasCloud != null) gasCloud.Play();

        Rigidbody2D playerRb = other.GetComponent<Rigidbody2D>();
        if (playerRb != null)
        {
            Vector2 knockbackDir = (other.transform.position - transform.position).normalized;
            playerRb.linearVelocity = Vector2.zero;
            playerRb.AddForce(knockbackDir * knockbackForce, ForceMode2D.Impulse);
        }

        PlayerController pc = other.GetComponent<PlayerController>();
        if (pc != null) pc.FlashHit();

        StartCoroutine(DamageCooldown());
    }
}