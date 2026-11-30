using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CollisionHandler : MonoBehaviour
{   
    [SerializeField] float delayNextLevel = 2f;
    [SerializeField] AudioClip successAudio;
    [SerializeField] AudioClip explosionAudio;
    [SerializeField] ParticleSystem successParticleEffect;
    [SerializeField] ParticleSystem explosionParticleEffect;
    AudioSource audioSource;
    bool isControllable = true;
    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    } 
    private void OnCollisionEnter(Collision collision)
    {   
        if(!isControllable) return;
        switch(collision.gameObject.tag)
        {
            case "Friendly": 
            Debug.Log("Everything is fine ");
            break;

            case "Finish":
            StartSuccessSequence();
            break;

            default:
            StartCrashSequence();
            break;
        }   
    }

    void StartSuccessSequence()
    {   
        isControllable = false;
        audioSource.Stop();
        GetComponent<PlayerMovement>().enabled = false;
        audioSource.PlayOneShot(successAudio);
        successParticleEffect.Play();
        Invoke("LoadNextLevel",delayNextLevel);
    }

    void StartCrashSequence()
    {   
        isControllable = false;
        audioSource.Stop();
        GetComponent<PlayerMovement>().enabled = false;
        audioSource.PlayOneShot(explosionAudio);
        explosionParticleEffect.Play();
        Invoke("ReloadLevel",delayNextLevel);
    }

    void LoadNextLevel()
        {
            int currentScene = SceneManager.GetActiveScene().buildIndex;
            int nextScence = currentScene + 1;
            if(nextScence == SceneManager.sceneCountInBuildSettings)
            {
                nextScence = 0;
            }
            SceneManager.LoadScene(nextScence);
        }
        void ReloadLevel()
        {
            int currentScene = SceneManager.GetActiveScene().buildIndex;
            SceneManager.LoadScene(currentScene);
        }
}
