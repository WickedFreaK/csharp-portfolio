using UnityEngine;

// [DisallowMultipleComponent]
// [RequireComponent(typeof(Rigidbody))]

public class AudioManager : MonoBehaviour{
    
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource uiSource;
    [SerializeField] private AudioSource ambienceSource;

    public static AudioManager Instance;

    private void Awake(){
        if (Instance != null && Instance != this){
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void PlaySFXOneShot(AudioClip clip){
        sfxSource.PlayOneShot(clip);
    }
    public void PlayUIOneShot(AudioClip clip){
        uiSource.PlayOneShot(clip);
    }

    public void PlayMusic(AudioClip clip){
        musicSource.Stop();
        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void StopMusic(){
        musicSource.Stop();
    }

    public void PlayAmbience(AudioClip clip){
    ambienceSource.Stop();
    ambienceSource.clip = clip;
    ambienceSource.loop = true;
    ambienceSource.Play();
}

public void StopAmbience(){
    ambienceSource.Stop();
}


    /*private void InitializeComponents(){
        = GetComponent<> ();
        if ( == null) Debug.LogError("Failed to get ", this);
    }
    private void Awake(){InitializeComponents();}*/
    

    /*
    private IEnumerator ExampleCoroutine(){
        
        yield return null;
    }
    */
    

    // private void Start(){
    
    // }
    

    // private void Update(){
    
    // }

    
    // private void LateUpdate(){
    
    // }

    
    // private void FixedUpdate(){
    
    // }

    

}