using UnityEngine;
using System.Collections;

// RE Siase Student Number: 222052986
// Game Mechanic: Banana collectible that gives extra life 
public class Banana : MonoBehaviour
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
        animator.SetTrigger("Collected");         // play collection animation
        StartCoroutine(DestroyAfterAnimation());

        // give extra life
        GameManager.Instance.AddLife();

    }
    IEnumerator DestroyAfterAnimation()
    {
        yield return new WaitForSeconds(0.2f); // destroy quickly
        Destroy(gameObject);
    }
}