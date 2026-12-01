using Unity.VisualScripting;
//using UnityEditor.VisionOS;
using UnityEngine;
using System.Collections;
using UnityEngine.UI;


public class CombatManager : MonoBehaviour
{
    public static CombatManager Instance;
    private PlayerScript player;
    private PlayerMovement playerMovement;
    private EnemyScript currentEnemy;
    private BossScript currentBoss;

    public bool BossCombat;

    // Prefabs
    [SerializeField] private GameObject freezePrefab;
    [SerializeField] private GameObject smokePrefab;

    // Values
    private bool playerDead = false;

    // Setters
    public void SetPlayer(PlayerScript player) { this.player = player; }
    public void SetPlayerMovement(PlayerMovement player) { playerMovement = player; }

    private void OnDisable()
    {
        Debug.Log("!!! COMBAT MANAGER DISABLED !!!");
    }

    private void OnDestroy()
    {
        Debug.Log("!!! COMBAT MANAGER DESTROYED !!!");
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        currentEnemy = null;
        currentBoss = null;
    }

    public void StartCombat(Transform enemy)
    {
        currentEnemy = enemy.GetComponent<EnemyScript>();
        currentBoss = enemy.GetComponent<BossScript>();

        if (currentBoss != null)
        {
            BossCombat = true;
        }
        else {
            BossCombat = false;
        }
        SpellController.Instance.ActivateSpellButtons(enemy);


        StartCoroutine(CombatLoop());
    }

    public IEnumerator CombatLoop()
    {
        bool bothAlive = true;

        while (bothAlive)
        { if (!BossCombat) { //normal enemy
                yield return StartCoroutine(player.ChooseAttack(currentEnemy));

                yield return new WaitForSeconds(1f);

                if (!CheckHealth())
                {
                    bothAlive = false;
                    break;
                }

                yield return StartCoroutine(currentEnemy.Atk());

                yield return new WaitForSeconds(1f);

                if (!CheckHealth())
                {
                    bothAlive = false;
                    break;
                }
            }
        else
            { //boss enemy
                yield return StartCoroutine(player.ChooseAttack(currentBoss));
                yield return new WaitForSeconds(1f);
                if (!CheckHealth())
                {
                    bothAlive = false;
                    yield return new WaitForSeconds(1f);
                    break;
                }

                
                yield return StartCoroutine(currentBoss.Atk());
                yield return StartCoroutine(currentBoss.Atk2());
                yield return new WaitForSeconds(1f);
                if (!CheckHealth())
                {
                    bothAlive = false;
                    break;
                }
            }

        }

        EndCombat();
    }

    public void EndCombat()
    {
        SpellController.Instance.DisableSpellButtons();
        currentEnemy = null;

        if (!playerDead)
        {
            playerMovement.ExitCombat();
        }
    }

    private bool CheckHealth()
    {
        if(!BossCombat)
        {
            if (currentEnemy.GetHealth() > 0 && player.GetHealth() > 0)
            {
                return true;
            }
        }
        else
        {
            if (currentBoss.GetHealth() > 0 && player.GetHealth() > 0)
            {
                return true;
            }
        }
        

        
        
        if (player.GetHealth() <= 0)
        {
            playerDead = true;
            return false;
        } else
        {
            return false;
        }
    }






    // CONDITIONS

    public void FreezeEnemy()
    {
        Vector3 spawnPosition = currentEnemy.transform.position;

        GameObject spawnedFreeze = Instantiate(freezePrefab, spawnPosition, Quaternion.identity);
        FreezeScript freezeScript = spawnedFreeze.GetComponent<FreezeScript>();

        freezeScript.Freeze(currentEnemy);
    }

    public void HidePlayer()
    {
        Vector3 spawnPosition = player.transform.position;

        GameObject spawnedSmoke = Instantiate(smokePrefab, spawnPosition, Quaternion.identity);
        SmokeScript smokeScript = spawnedSmoke.GetComponent<SmokeScript>();

        smokeScript.Hide(player);
    }
}
