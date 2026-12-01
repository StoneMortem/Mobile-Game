using UnityEngine;
using System.Collections;

public class FireballScript : MonoBehaviour
{
    private int damage = 10; // Determined by upgrades later

    void Awake()
    {
        damage = PlayerPrefs.GetInt("FireballDamage", 10);
    }

    public IEnumerator Fireball(EnemyScript enemy)
    {
        Animator fireballAnimator = GetComponent<Animator>();
        fireballAnimator.Play("Fireball");
        AnimatorStateInfo state = fireballAnimator.GetCurrentAnimatorStateInfo(0);
        yield return new WaitForSeconds(state.length);

        StartCoroutine(enemy.Dmg(damage));

        Destroy(gameObject);
    }
    public IEnumerator Fireball(BossScript enemy)
    {
        Animator fireballAnimator = GetComponent<Animator>();
        fireballAnimator.Play("Fireball");
        AnimatorStateInfo state = fireballAnimator.GetCurrentAnimatorStateInfo(0);
        yield return new WaitForSeconds(state.length);

        StartCoroutine(enemy.Dmg(damage));

        Destroy(gameObject);
    }

    public IEnumerator WormFireball(PlayerScript player, float damage)
    {
        Animator fireballAnimator = GetComponent<Animator>();
        fireballAnimator.Play("Attack2");
        AnimatorStateInfo state = fireballAnimator.GetCurrentAnimatorStateInfo(0);
        yield return new WaitForSeconds(state.length);
        StartCoroutine(player.TakeDamage(damage));
        Destroy(gameObject);
    }
}
