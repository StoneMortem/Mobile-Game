using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class DungeonSpawner : MonoBehaviour
{
    [Header("NORMAL ROOMS")]
    [SerializeField] GameObject[] roomPrefabs;
    [SerializeField] GameObject entrancePrefab;
    [SerializeField] GameObject exitPrefab;

    [Header("BOSS ROOMS")]
    [SerializeField] GameObject[] bossRoomPrefabs;
    [SerializeField] GameObject bossEntrancePrefab;
    [SerializeField] GameObject bossExitPrefab;

    [Header("ENEMIES")]
    [SerializeField] Transform[] enemyPrefabs;
    [SerializeField] Transform[] bossPrefabs;

    [Header("PLAYER")]
    [SerializeField] Transform playerPrefab;
    [SerializeField] Transform playerSpawner;

    [Header("VALUES")]
    int roomAmount = 8;
    int currentRoom = 0;
    private float nextRoom = 0f;

    [Header("UI")]
    [SerializeField] TextMeshProUGUI dungeonCompleteText;
    public Button adButton;
    public Button noAdButton;

    void Awake()
    {
        adButton.gameObject.SetActive(false);
        noAdButton.gameObject.SetActive(false);
    }

    void Start()
    {
        int level = PlayerPrefs.GetInt("Level", 1);
        bool bossLevel = (level % 5 == 0);

        dungeonCompleteText.text = " ";

        // Entrance is always first
        GameObject newRoomObject;
        if (!bossLevel)
            newRoomObject = Instantiate(entrancePrefab, new Vector3(nextRoom, 0f, 0f), Quaternion.identity);
        else
            newRoomObject = Instantiate(bossEntrancePrefab, new Vector3(nextRoom, 0f, 0f), Quaternion.identity);

        RoomScript newRoom = newRoomObject.GetComponent<RoomScript>();
        float roomWidth = newRoom.GetWidth();
        nextRoom += roomWidth - 6; // Dunno why only this works, fix it later

        roomAmount = RandomizeRoomCount(level);

        for (int i = 0; i < roomAmount; i++)
        {
            if (!bossLevel)
                SpawnRoom(roomPrefabs, bossLevel);
            else
                SpawnRoom(bossRoomPrefabs, bossLevel);
        }

        //Spawn Exit last
        SpawnExit(bossLevel);

        Transform player = Instantiate(playerPrefab, playerSpawner.position, Quaternion.identity);
        PlayerScript playerScript = player.GetComponent<PlayerScript>();
        PlayerMovement playerMovement = player.GetComponent<PlayerMovement>();

        Debug.Log("Playerscript: " + playerScript);

        CombatManager.Instance.SetPlayer(playerScript);
        CombatManager.Instance.SetPlayerMovement(playerMovement);
    }

    int RandomizeRoomCount(int level)
    {
        int count = 0;

        if (level <= 5)
            count = Random.Range(2, 4);
        else if (level <= 10)
            count = Random.Range(3, 5);
        else if (level <= 20)
            count = Random.Range(3, 6);
        else if (level <= 20)
            count = Random.Range(3, 7);
        else if (level <= 30)
            count = Random.Range(4, 9);
        else if (level <= 40)
            count = Random.Range(5, 10);
        else if (level <= 50)
            count = Random.Range(6, 11);
        else
            count = Random.Range(7, 11);


        return count;
    }

    void SpawnRoom(GameObject[] roomList, bool bossLevel)
    {
        int randomIndex = Random.Range(0, roomList.Length);

        GameObject newRoomObject = Instantiate(roomList[randomIndex], new Vector3(nextRoom, 0f, 0f), Quaternion.identity);
        RoomScript newRoom = newRoomObject.GetComponent<RoomScript>();

        float roomWidth = newRoom.GetWidth();

        nextRoom += roomWidth;

        Transform enemySpawn = newRoom.transform.Find("Enemy Spawner");

        currentRoom++;

        if (currentRoom == roomAmount)
        {
            if(bossLevel)
            {
                SpawnEnemy(enemySpawn, newRoom, true);
            } else
                SpawnEnemy(enemySpawn, newRoom, false);
        } else
            SpawnEnemy(enemySpawn, newRoom, false);
    }

    void SpawnExit(bool bossLevel)
    {
        GameObject newRoomObject;
        if (!bossLevel)
            newRoomObject = Instantiate(exitPrefab, new Vector3(nextRoom, 0f, 0f), Quaternion.identity);
        else
            newRoomObject = Instantiate(bossExitPrefab, new Vector3(nextRoom, 0f, 0f), Quaternion.identity);

        Transform completeDungeonTrigger = newRoomObject.transform.Find("Dungeon Complete Trigger");
        DungeonCompleteScript dcScript = completeDungeonTrigger.GetComponent<DungeonCompleteScript>();

        dcScript.SetDungeonCompleteText(dungeonCompleteText);
        dcScript.SetAdButton(adButton);
        dcScript.SetNoAdButton(noAdButton);
    }

    void SpawnEnemy(Transform enemySpawn, RoomScript room, bool boss)
    {
        Transform enemy;

        if (!boss)
        {
            int randomIndex = Random.Range(0, enemyPrefabs.Length);

            enemy = Instantiate(enemyPrefabs[randomIndex], enemySpawn.position, Quaternion.identity);
        } else
        {
            int randomIndex = Random.Range(0, bossPrefabs.Length);

            enemy = Instantiate(bossPrefabs[randomIndex], enemySpawn.position, Quaternion.identity);
        }

        // Find combat trigger and assign enemy to it
        Transform combatTrigger = room.transform.Find("Combat Trigger");
        CombatScript combatScript = combatTrigger.GetComponent<CombatScript>();

        combatScript.SetEnemy(enemy);
    }
}
