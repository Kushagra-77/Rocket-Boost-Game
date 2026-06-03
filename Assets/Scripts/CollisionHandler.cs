using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
public class CollisionHandler : MonoBehaviour
{
    private AudioSource audioSouce;
    [SerializeField] private AudioClip sfxCrash;
    [SerializeField] private AudioClip sfxFinish;
    [SerializeField] float delayTime = 2f;

    [SerializeField] private ParticleSystem vfxfinish;
    [SerializeField] private ParticleSystem vfxcrash;

    bool isControllable = false;

    private void Start()
    {
        audioSouce = GetComponent<AudioSource>();
    }

    private void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Application.Quit();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (isControllable)
        {
            return;
        }
        switch (collision.gameObject.tag)
        {
            case "Friendly":
                Debug.Log("Starting Platforn");
                break;
            case "Fuel":
                Debug.Log("Fuel hai ye");
                break;
            case "Finish":
                Debug.Log("Jeet gaye");
                StartFinishSequence();
                break;
            default:
                Debug.Log("Obstacle hai ye");
                StartCrashSequence();
                
                break;
        }
    }

    void StartFinishSequence()
    {
        vfxfinish.Play();
        audioSouce.Stop();
        audioSouce.PlayOneShot(sfxFinish);
        GetComponent<Movement>().enabled = false;
        Invoke("NextScene", delayTime);
    }
    void StartCrashSequence()
    {
        vfxcrash.Play();
        audioSouce.Stop();
        isControllable = true;
        audioSouce.PlayOneShot(sfxCrash);
        GetComponent<Movement>().enabled = false;
        Invoke("ReloadScene", delayTime);

    }
    private void NextScene()
    {
        int currscene = SceneManager.GetActiveScene().buildIndex;
        int nextscene = currscene + 1;
        if(currscene == SceneManager.sceneCountInBuildSettings - 1) 
        {
            nextscene = 1;
        }
        SceneManager.LoadScene(nextscene);
    }
    private void ReloadScene()
    {
        int currscene = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currscene);
    }


}
