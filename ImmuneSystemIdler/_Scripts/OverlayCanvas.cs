using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

// [DisallowMultipleComponent]
// [RequireComponent(typeof(Rigidbody))]

public class OverlayCanvas : MonoBehaviour{
   
    [SerializeField] private TextMeshProUGUI infectedTextAllTime;
    [SerializeField] private TextMeshProUGUI infectedTextCurrent;
    [SerializeField] private TextMeshProUGUI taggedText;
    [SerializeField] private TextMeshProUGUI killedText;
    [SerializeField] private TextMeshProUGUI cleanedText;

    [SerializeField] private Button bottonStartInfection;
    [SerializeField] private Button buttonSpawnScanner;
    [SerializeField] private Button buttonSpawnKiller;
    [SerializeField] private Button buttonSpawnCleaner;
    [SerializeField] private Button buttonRestartAll;

    [SerializeField] private GameObject prefabScanner;
    [SerializeField] private GameObject prefabKiller;
    [SerializeField] private GameObject prefabCleaner;

    [SerializeField] private TextMeshProUGUI scannerCountText;
    [SerializeField] private TextMeshProUGUI killerCountText;
    [SerializeField] private TextMeshProUGUI cleanerCountText;

    [SerializeField] private TMP_InputField settingInfectionSpeed;
    [SerializeField] private TMP_InputField settingInfectionRadius;
    [SerializeField] private TMP_InputField settingScanDuration;


    private int infectedCountAllTime = 0;
    private int infectedCountCurrent = 0;
    private int taggedCount = 0;
    private int killedCount= 0;
    private int cleanedCount = 0;

    private int cellCountScanner = 0;
    private int cellCountKiller= 0;
    private int cellCountCleaner = 0;



    public static OverlayCanvas Instance;

    private void Awake(){
        if (Instance != null && Instance != this){
            Destroy(gameObject);
            return;
        }
        Instance = this;


    }


    public void UpdateInfectedCount(){
        infectedCountAllTime++;
        infectedCountCurrent++;
        infectedTextAllTime.text = infectedCountAllTime.ToString();
        infectedTextCurrent.text = infectedCountCurrent.ToString();
    }

    public void UpdateTaggedCount(){
        taggedCount++;
        taggedText.text = taggedCount.ToString();
    }

    public void UpdateKilledCount(){
        killedCount++;
        killedText.text = killedCount.ToString();
    }

    public void UpdateCleanedCount(){
        cleanedCount++;
        infectedCountCurrent--;
        cleanedText.text = cleanedCount.ToString();
        infectedTextCurrent.text = infectedCountCurrent.ToString();

    }

    public void StartInfection(){
        MapManager.Instance.StartInfection();
    }

    public void SpawnScanner(){
        TCell newCell = Instantiate(prefabScanner, Vector3.zero, Quaternion.identity).GetComponent<TCell>();
        MapManager.Instance.AddCellToList(newCell);
        cellCountScanner++;
        scannerCountText.text = "  Active: " + cellCountScanner.ToString();
    }

    public void SpawnKiller(){
        KillerCell newCell = Instantiate(prefabKiller, Vector3.zero, Quaternion.identity).GetComponent<KillerCell>();
        MapManager.Instance.AddCellToList(newCell);
        cellCountKiller++;
        killerCountText.text = "  Active: " + cellCountKiller.ToString();
    }

    public void SpawnCleaner(){
        SanitorCell newCell = Instantiate(prefabCleaner, Vector3.zero, Quaternion.identity).GetComponent<SanitorCell>();
        MapManager.Instance.AddCellToList(newCell);
        cellCountCleaner++;
        cleanerCountText.text = "  Active: " + cellCountCleaner.ToString();

    }

    public void ReloadScene(){
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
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