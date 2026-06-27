using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class CollisionHandler : MonoBehaviour
{
     private AudioSource audioSource;

    [SerializeField] private float delayTime = 1f;

    [SerializeField] private AudioClip sfxFinish;
    [SerializeField] private AudioClip sfxCrash;

    [SerializeField] private ParticleSystem vfxCrash;
    [SerializeField] private ParticleSystem vfxFinish;

    bool isControllable = false;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        //CheckDevugKeys();

        CheckForQuit();
    }

    private static void CheckForQuit()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Application.Quit();
        }
    }

   /* private void CheckDevugKeys()
    {
        if (Keyboard.current.xKey.wasPressedThisFrame)
        {
            LoadNextLevel();
        }

        if (Keyboard.current.cKey.wasPressedThisFrame)
        {
            isControllable = !isControllable;
        }
    }*/

    private void OnCollisionEnter(Collision collision)
    {
        if(isControllable)
        {
            return;
        }

        switch(collision.gameObject.tag)
        {
            case "Friendly":
                Debug.Log("Friendly");
                    break;
            case "Finish":
                StartFinishSequence();
                    break;
            default:
                StratCrashSequence();
                break;
        }
    }

    private void StartFinishSequence()
    {
        isControllable = true;
        vfxFinish.Play();
        audioSource.Stop();
        audioSource.PlayOneShot(sfxFinish);
        GetComponent<Movement>().enabled = false;
        Invoke("LoadNextLevel", delayTime);
    }
    
    private void StratCrashSequence()
    {
        isControllable = true;
        vfxCrash.Play();   
        audioSource.PlayOneShot(sfxCrash);
        GetComponent<Movement>().enabled = false;
        Invoke("ReloadScene", delayTime);
    }
    private void LoadNextLevel()
    {
        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        int nextIndex = currentIndex + 1;
        if(currentIndex == SceneManager.sceneCountInBuildSettings-1)
        {
            nextIndex = 0;
        }
        SceneManager.LoadScene(nextIndex);
    }
    private void ReloadScene()
    {
        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentIndex);
    }
}
