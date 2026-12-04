using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;

public class MapManager : MonoBehaviour{


    public static MapManager Instance;
    [SerializeField] private PolygonCollider2D mapCollider;
    [SerializeField] private GameObject cellNeutral;
    [SerializeField] private int neutralCellSpawnAmount;
    [SerializeField] private Transform cellParentTransform;
    [SerializeField] private float distanceBetweenCells = 0.9f;

    private Bounds bounds;
    
    [HideInInspector] public List <TCell> tCells = new List<TCell>();
    [HideInInspector] public List <KillerCell> killerCells = new List<KillerCell>();
    [HideInInspector] public List <SanitorCell> sanitorCells = new List<SanitorCell>();

    private List<Cell> cells = new List<Cell>();
    public IReadOnlyList<Cell> GetCells(){
        return cells;
    }

    // AWAKE()
    private void Awake(){
        if (Instance != null && Instance != this){
            Destroy(gameObject);
            return;
        }else{ Instance = this; }

        bounds = mapCollider.bounds;
    }

    public Cell GetRandomCell(){
        return cells[UnityEngine.Random.Range(0, cells.Count)];
    }


    public void AddCellToList(TCell cell){
        tCells.Add(cell);
    }public void AddCellToList(KillerCell cell){
        killerCells.Add(cell);
    }public void AddCellToList(SanitorCell cell){
        sanitorCells.Add(cell);
    }


    /// <summary>Searches nearby cells and returns a list of matching ones, sorted by closest first.</summary>
    /// <returns>True if at least one matching cell was found, otherwise false.</returns>
    public bool SearchForCellsRadius(out List<Cell> foundCells, Vector2 location, float searchRadius, Cell.CellState searchedCellState){
        Collider2D[] collider2Ds = Physics2D.OverlapCircleAll(location, searchRadius);
        foundCells = new List<Cell>();
        for (int i = 0; i < collider2Ds.Length; i++){
            if (collider2Ds[i].TryGetComponent<Cell>(out Cell cell) && cell.GetCellState() == searchedCellState) foundCells.Add(cell);
        }
        if(foundCells.Count == 0) return false;
        foundCells.Sort(delegate (Cell a, Cell b){
            return CompareCellsReturnCloser(a,b,location);
        }); 
        return true;
    }

    private int CompareCellsReturnCloser(Cell a, Cell b, Vector2 location){
        float ourDistanceToA = Vector2.Distance(location, a.transform.position);
        float ourDistanceToB = Vector2.Distance(location, b.transform.position);
        return ourDistanceToA.CompareTo(ourDistanceToB);
    }

    private void PopulateWorld(int neutralCellSpawnAmount){
        for(int i = 0; i < neutralCellSpawnAmount; i++){
            if(FindCellSpawnLocation(out Vector2 validLocation)) cells.Add(Instantiate(cellNeutral.transform, validLocation, Quaternion.identity, cellParentTransform).GetComponent<Cell>());
        }
    }

    private bool IsEnoughDistanceBetweenOtherCells(Vector2 location){
        if(cells.Count <= 0) return true;
        for(int i = 0; i < cells.Count; i++){
            if(Vector2.Distance(location, cells[i].transform.position) <= distanceBetweenCells) return false;
        }
            return true;
    }

    private bool FindCellSpawnLocation(out Vector2 validLocation){
        validLocation = Vector2.zero;
        int maxTries = 300; 
        for(int i = 0; i < maxTries; i++){
        validLocation = new Vector2(UnityEngine.Random.Range(bounds.min.x,bounds.max.x),UnityEngine.Random.Range(bounds.min.y,bounds.max.y));
        // Is the Location overlapping (inside) the Map Collider? If not try Again.
        // TODO: Cells will still when to close to the Map Collider Stick out. We need to prevent that in the future.
        if(!mapCollider.OverlapPoint(validLocation)) continue;
        if(IsEnoughDistanceBetweenOtherCells(validLocation)) return true;
        }
        Debug.Log("Could not fully populate map with Cells");
        return false;
    }

    public void StartInfection(){
        int startThisManyInfections = 2;
        for(int i = 0;i < startThisManyInfections ;i++){
            cells[UnityEngine.Random.Range(0, cells.Count)].SetCellState(Cell.CellState.Infected);
        }
    }

    // START()
    private void Start(){
        PopulateWorld(this.neutralCellSpawnAmount);
    }

}


