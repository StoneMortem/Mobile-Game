using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EnemyScript : MonoBehaviour
{
    public float atkInterval;
    public float health;
    private float maxHealth;
    public int level;
    public float dmg;
    public bool canAtk = true;
    private bool frozen = false;
    private float frozenTime = 0;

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

    AudioManager audioManager;


    //later, we will probably have an ENUM dictating which enemy type spawns (and any particular stats unique to them)
    //but for now, I just want to create a generic enemy

    // Getters
    public float GetHealth() { return health; }


    private void Awake()
    {

        audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();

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
        maxHealth = 5 + 6 * PS.lvl;
        health = maxHealth;
        level = PS.lvl;
        dmg = level;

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

            if (frozenTime <= 0f)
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
            Debug.Log("Enemy attack started");

            anim.Play("Attack");

            yield return null;
            AnimatorStateInfo state = anim.GetCurrentAnimatorStateInfo(0);
            yield return new WaitForSeconds(state.length);

            float randomDamage = Random.Range(1.5f, 2.5f);

            StartCoroutine(PS.TakeDamage(randomDamage));
            yield return new WaitForSeconds(.5f);

            anim.Play("Idle");
        }
    }
    public IEnumerator Dmg(float damage)
    {
        damageText.text = $"{damage}";

        Debug.Log("Enemy took " + damage + ". Remaining health: " + health);
        if (!anim.GetCurrentAnimatorStateInfo(0).IsName("Attack"))
        {
            anim.Play("Hurt");
        }
        
        StartCoroutine(ColorShift());
        health -= damage;
        healthBar.value = health;

        if (health <= 0)
        {
            canAtk = false;
            Die();

        }
        else {
            yield return new WaitForSeconds(.5f);
            damageText.text = "";
        }

    }

    public IEnumerator ColorShift()
    {//turns red on taking damage
     //turns back to white after .2 seconds if it doesn't die.
        sr.color = Color.red;
        yield return new WaitForSeconds(.2f);
        sr.color = Color.white;
    }


    private void Die()
    {
        audioManager.PlaySFX(audioManager.enemy_death_s);
        anim.Play("Death");
        //PS.gold += level * 2;
        PS.kills += 1;
        if (PS.kills % 2 == 0)
        {
            PS.lvl += 1;
            Debug.Log("Player leveled up to level " + PS.lvl + "!");
        }
        Debug.Log("BLEHH!!! Player gained " + level*2 + "gold!");
        canAtk = false;
        Destroy(gameObject,.5f);
        spawnPosition = new Vector2(transform.position.x, (float)-0.36);
        Instantiate(coinsPrefab, spawnPosition, Quaternion.identity);
        audioManager.PlaySFX(audioManager.coin_collection_s);


    }

    public IEnumerator AtkCooldown()
    {
        canAtk = false;
        yield return new WaitForSeconds(atkInterval);
        canAtk = true;
    }

    public void Freeze(float frozenTime)
    {
        Debug.Log("FROZEN: " + gameObject.name + " for " + frozenTime + " seconds");

        this.frozenTime = frozenTime;

        frozen = true;
    }
}
