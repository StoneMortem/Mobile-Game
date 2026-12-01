using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DungeonCompleteScript : MonoBehaviour
{
    public static DungeonCompleteScript Instance;

    [Header("UI")]
    private TextMeshProUGUI dungeonCompleteText;
    private Button adButton;
    private Button noAdButton;

    AudioManager audioManager;
    // SETTERS
    public void SetDungeonCompleteText(TextMeshProUGUI dungeonCompleteText) { this.dungeonCompleteText = dungeonCompleteText; }
    public void SetAdButton(Button button) { adButton = button; }
    public void SetNoAdButton(Button button) { noAdButton = button; }

    void Awake()
    {
        SetDungeonCompleteText(GameObject.Find("Dungeon Complete Text").GetComponent<TextMeshProUGUI>());
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        dungeonCompleteText.text = " ";
        audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            CameraScript.Instance.SetFollowPlayer(false);
            audioManager.PlaySFX(audioManager.dungeon_complete_s);
            dungeonCompleteText.text = "Dungeon Completed!";

            int level = PlayerPrefs.GetInt("Level", 1);
            PlayerPrefs.SetInt("Level", level + 1);

            StartCoroutine(ToUpgradeScreen(4f));
        }
    }

    private IEnumerator ToUpgradeScreen(float linger)
    {
        yield return new WaitForSeconds(linger);

        SceneManager.LoadSceneAsync(3);
    }

    public void DungeonFailed()
    {
        // Player always gets at least a little gold even when failing
        int currentGold = PlayerPrefs.GetInt("Saved Gold");
        int level = PlayerPrefs.GetInt("Level");
        int coins = Random.Range(1, 4) * level;

        PlayerScript.Instance.FailedDungeonCoins(coins);
        audioManager.PlaySFX(audioManager.dungeon_fail_s);
        dungeonCompleteText.text = "Dungeon Failed...";

        // Turn on buttons after a few seconds

        StartCoroutine(FailedButtons(2f));
    }

    private IEnumerator FailedButtons(float linger)
    {
        yield return new WaitForSeconds(linger);

        adButton.gameObject.SetActive(true);
        noAdButton.gameObject.SetActive(true);

        int goldCollected = PlayerScript.Instance.GetGoldCollected();
        TextMeshProUGUI text = noAdButton.GetComponentInChildren<TextMeshProUGUI>();

        text.text = "To Upgrade screen\nlose " + (goldCollected * 20 / 100) + " gold";

        adButton.onClick.AddListener(ReviveWithAd);
        noAdButton.onClick.AddListener(NoRevive);
    }



    // BUTTON METHODS

    public void ReviveWithAd()
    {
        // Ad and revive logic here
    }

    public void NoRevive()
    {
        int goldCollected = PlayerScript.Instance.GetGoldCollected();
        int goldLost = goldCollected * 20 / 100;
        int goldRemaining = PlayerScript.Instance.goldAmt - goldLost;

        PlayerScript.Instance.goldAmt = goldRemaining;
        PlayerPrefs.SetInt("Saved Gold", goldRemaining);
        PlayerPrefs.Save();

        PlayerScript.Instance.UpdateCoinsCounter();

        StartCoroutine(ToUpgradeScreen(0f));
    }
}
