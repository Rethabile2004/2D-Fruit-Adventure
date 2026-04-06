using UnityEngine;
using System.Collections;

// RE Siase Student Number: 222052986
// Game Mechanic: Apple/Apple collectible that adds to score and plays collection animation
public class Collectible : MonoBehaviour
{
    private Animator animator;
    private bool collected = false;        // prevents double-collection

    private void Start()
    {
        animator = GetComponent<Animator>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected) return;                    // already collected
        if (!other.CompareTag("Player")) return;  // only player can collect

        collected = true;
        GameManager.Instance.AddApple();           // add to score

        animator.SetTrigger("Collected");         // play collection animation

        // detach particle system so it doesn't get destroyed with the apple
        ParticleSystem ps = GetComponent<ParticleSystem>();
        if (ps != null)
        {
            ps.transform.parent = null;
            ps.Play();
        }

        StartCoroutine(DestroyAfterAnimation());
    }

    IEnumerator DestroyAfterAnimation()
    {
        yield return new WaitForSeconds(0.2f); // destroy quickly
        Destroy(gameObject);
    }
}