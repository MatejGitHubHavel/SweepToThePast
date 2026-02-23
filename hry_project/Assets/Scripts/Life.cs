using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Life : MonoBehaviour
{
    private bool isAlreadyDead = false;
    public bool isCheckpointActivated = false;
    private bool firstDeathOccurred = false;
    public Vector3 checkpoint;
    private Animator animator;
    public AudioSource deadSound1;
    public AudioSource deadSound2;   
    public AudioSource deadSound3;
    public AudioSource deadSound4; 
    // Start is called before the first frame update
    public void Awake()
    {
        isCheckpointActivated = false;
        animator = GetComponent<Animator>();
        DisableDeathSounds();
    }
    public void OnDie()
    {
        if (isAlreadyDead) return;
        isAlreadyDead = true;
        animator.SetTrigger("Die");
        GetComponent<PlayerMovement>().enabled = false;
        GetComponent<Rigidbody2D>().velocity = new Vector2(0, 0);

        if (!firstDeathOccurred)
        {
            EnableDeathSounds();
            firstDeathOccurred = true;
        }

        PlayRandomDeathSound();

        if (isCheckpointActivated && checkpoint != null)
        {
            StartCoroutine(revive());
            return;
        }
        
        StartCoroutine(resetLevel());
    }

    private void PlayRandomDeathSound()
    {
        // Create an array of all death sounds
        AudioSource[] deathSounds = { deadSound1, deadSound2, deadSound3, deadSound4 };

        // Generate a random index between 0 and the number of sounds
        int randomIndex = Random.Range(0, deathSounds.Length);

        // Play the randomly selected death sound
        if (deathSounds[randomIndex] != null)
            deathSounds[randomIndex].Play();
    }

    private IEnumerator resetLevel()
    {
        yield return new WaitForSeconds(2.5f);
        string currentSceneName = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(currentSceneName);

    }

    private IEnumerator revive()
    {
        yield return new WaitForSeconds(2.5f);
        GameEvents.current.LoadSavedChechpointTrigger();
        isAlreadyDead = false;
        transform.position = checkpoint; 
        GetComponent<PlayerMovement>().enabled = true;
        animator.SetTrigger("Revive");
    }

    public void setCheckpoint(Vector3 checkpoint)
    {
        Debug.Log("chekpoint");
        this.checkpoint = checkpoint;
        isCheckpointActivated = true;
    }

    private void DisableDeathSounds()
    {
        if (deadSound1) deadSound1.enabled = false;
        if (deadSound2) deadSound2.enabled = false;
        if (deadSound3) deadSound3.enabled = false;
        if (deadSound4) deadSound4.enabled = false;
    }

    private void EnableDeathSounds()
    {
        if (deadSound1)
        {
            deadSound1.enabled = true;
            deadSound1.Stop();
        }
        if (deadSound2)
        {
            deadSound2.enabled = true;
            deadSound2.Stop();
        }
        if (deadSound3)
        {
            deadSound3.enabled = true;
            deadSound3.Stop();
        }
        if (deadSound4)
        {
            deadSound4.enabled = true;
            deadSound4.Stop();
        }
    }

}
