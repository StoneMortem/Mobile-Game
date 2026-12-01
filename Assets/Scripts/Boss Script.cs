using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class BossScript : MonoBehaviour
{
    public float atk2Interval;
    public float atkInterval;
    public float health;
    private float maxHealth;
    public int level;
    public float dmg;
    public float dmg2;
    public bool canAtk1 = true;
    public bool canAtk2 = true;
    private bool frozen = false;
    private bool dead = false;
    private float frozenTime = 0;

    [SerializeField] GameObject FireWormProj;

    Vector2 spawnPosition;

    // UI
    [SerializeField] TMP_Text damageText;
    private Slider healthBar;

    //ADDING HANDLING FOR MULTIPLE ATTACKS LATER ON

    private Animator anim;

    GameObject Player;
    PlayerScript PS;
    SpriteRenderer sr;

    public GameObject coinsPrefab;


    
    public float GetHealth() { return health; }


    private void Awake()
    {



        // UI
        healthBar = GetComponentInChildren<Slider>();
        healthBar.maxValue = maxHealth;
        healthBar.value = health;

        damageText = GetComponentInChildren<TMP_Text>();
        damageText.text = " ";
    }

    private void Start()
    {
        {
            Player = GameObject.FindGameObjectWithTag("Player");
            PS = Player.GetComponent<PlayerScript>();
            sr = GetComponent<SpriteRenderer>();
            anim = GetComponent<Animator>();
        }

        //Placeholder stat assignment
        atkInterval = 1.5f;
        atk2Interval = 4f;
        maxHealth = 10 * PS.lvl;
        health = maxHealth;
        level = PS.lvl;
        dmg = level*1.5f;
        dmg2 = level * 2.5f;

        healthBar.maxValue = maxHealth;
        healthBar.value = health;

        anim.Play("Idle");
    }


    //void Update()
    //{
    //    if (canAtk)
    //    {
    //        Debug.Log("Attacking Player");
    //        Atk();

    //    }

    //}

    void Update()
    {
        if (frozen)
        {
            frozenTime -= Time.deltaTime;

            if (frozenTime <= 0f && !dead)
            {
                frozen = false;
                anim.enabled = true;
            }
            else
            {
                anim.enabled = false;
            }
        }
    }

    public IEnumerator Atk()
    {
        if (!frozen)
        {
            canAtk2 = false;
            Debug.Log("Boss enemy attack started");

            anim.Play("Attack1");

            yield return null;
            AnimatorStateInfo state = anim.GetCurrentAnimatorStateInfo(0);
            yield return new WaitForSeconds(state.length);

            float randomDamage = Random.Range(dmg-3f, dmg);

            StartCoroutine(PS.TakeDamage(randomDamage));
            yield return new WaitForSeconds(.5f);
            canAtk2 = true;
            StartCoroutine(AtkCooldown());
            anim.Play("Idle");
        }
    }

    public IEnumerator Atk2()
    {
        if (!frozen)
        {
            canAtk1 = false;
            if (gameObject.name == "Fire Worm(Clone)") // special handling for Fire Worm projectile attack
            {
                Debug.Log("Boss enemy attack 2 started");
                anim.Play("Attack1");
                yield return null;
                StartCoroutine(FireballAttack(PS));


            }
            else 
            {
                Debug.Log("Boss enemy attack 2 started");
                anim.Play("Attack2");
                yield return null;
                AnimatorStateInfo state = anim.GetCurrentAnimatorStateInfo(0);
                yield return new WaitForSeconds(state.length);
                float randomDamage = Random.Range(dmg2 - 3f, dmg2);
                StartCoroutine(PS.TakeDamage(randomDamage));
                yield return new WaitForSeconds(.5f);
                canAtk1 = true;
                anim.Play("Idle");
                //yield return new WaitForSeconds(atk2Interval);
                canAtk2 = true;
                StartCoroutine(Atk2Cooldown());
            }
           
        }
    }
    public IEnumerator Dmg(float damage)
    {
        damageText.text = $"{damage}";

        Debug.Log("Boss took " + damage + ". Remaining health: " + health);

        AnimatorStateInfo state = anim.GetCurrentAnimatorStateInfo(0);
        if (!state.IsName("Attack1") && !state.IsName("Attack2"))
            StartCoroutine(ColorShift());

        health -= damage;
        healthBar.value = health;

        if (health <= 0)
        {
            canAtk1 = false;
            canAtk2 = false;
            StartCoroutine(Die());

        }
        else
        {
            yield return new WaitForSeconds(.5f);
            damageText.text = "";
        }

    }
    IEnumerator FireballAttack(PlayerScript player)
    {
        //fireball = false;

        Vector3 spawnPosition = player.transform.position;
        AnimatorStateInfo state = anim.GetCurrentAnimatorStateInfo(0);
        yield return new WaitForSeconds(state.length);
        

        GameObject spawnedFireball = Instantiate(FireWormProj, spawnPosition, Quaternion.identity);
        FireballScript fireballScript = spawnedFireball.GetComponent<FireballScript>();
        float randomDamage = Random.Range(dmg2 - 3f, dmg2);
        
        yield return StartCoroutine(fireballScript.WormFireball(player, randomDamage));
        
        yield return new WaitForSeconds(.5f);
        canAtk1 = true;
        anim.Play("Idle");
        //yield return new WaitForSeconds(atk2Interval);
        canAtk2 = true;
    }

    public IEnumerator ColorShift()
    {//turns red on taking damage
     //turns back to white after .2 seconds if it doesn't die.
        sr.color = Color.red;
        yield return new WaitForSeconds(.2f);
        sr.color = Color.white;
    }


    private IEnumerator Die()
    {
        anim.Play("Death");
        yield return null;
        AnimatorStateInfo state = anim.GetCurrentAnimatorStateInfo(0);
        yield return new WaitForSeconds(state.length);
        dead = true;

        //PS.gold += level * 2;
        PS.kills += 1;
        if (PS.kills % 2 == 0)
        {
            PS.lvl += 1;
            Debug.Log("Player leveled up to level " + PS.lvl + "!");
        }
        Debug.Log("BLEHH!!! Player gained " + level * 2 + "gold!");
        canAtk1 = false;
        canAtk2 = false;
        Destroy(gameObject, .5f);
        spawnPosition = new Vector2(transform.position.x, (float)-0.36);
        Instantiate(coinsPrefab, spawnPosition, Quaternion.identity);


    }

    public IEnumerator AtkCooldown()
    {
        canAtk1 = false;
        yield return new WaitForSeconds(atkInterval);
        canAtk1 = true;
    }

    public IEnumerator Atk2Cooldown()
    {
        canAtk2 = false;
        yield return new WaitForSeconds(atk2Interval);
        canAtk2 = true;
    }

    public void Freeze(float frozenTime)
    {
        Debug.Log("FROZEN: " + gameObject.name + " for " + frozenTime + " seconds");

        this.frozenTime = frozenTime;

        frozen = true;
    }
}
