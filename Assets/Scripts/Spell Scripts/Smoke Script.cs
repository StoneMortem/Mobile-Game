using UnityEngine;

public class SmokeScript : MonoBehaviour
{
    private float smokeTimer = 5f; // Determined by upgrades later
    private float cooldown = 20f; // Determined by upgrades later
    AudioManager audioManager;

    private void Awake()
    {
        audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
    }
    // Update is called once per frame
    void Update()
    {
        smokeTimer -= Time.deltaTime;

        if (smokeTimer <= 0f)
        {
            Destroy(gameObject);
        }
    }

    public void Hide(PlayerScript player)
    {
        audioManager.PlaySFX(audioManager.smoke_s);
        player.Hide(smokeTimer);
        Animator smokeAnimator = GetComponent<Animator>();

        if (smokeAnimator == null)
        {
            Debug.LogError("No Animator found on the Freeze prefab!");
            return;
        }

        Debug.Log("Playing Freeze animation on " + gameObject.name);

        smokeAnimator.Play("Smoke");
    }
}
