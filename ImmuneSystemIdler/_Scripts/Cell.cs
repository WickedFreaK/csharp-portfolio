using System.Collections;
using System.Collections.Generic;
using UnityEngine;



// [DisallowMultipleComponent]
// [RequireComponent(typeof(Rigidbody))]
    
public class Cell : MonoBehaviour{
    
    [SerializeField] private Vector2 infectionSpreadIntervallMinMax;
    [SerializeField] private float infectionMaxRadius = 10f;
    [SerializeField] private int infectionTargetAmount = 1;
    [SerializeField] private SpriteRenderer spriteRenderer;
    private Coroutine spreadRoutine;
    private CellState cellState = CellState.Neutral;


    public enum CellState{
        Neutral,
        Infected,
        Tagged,
        Debris,
        Removed
    }



    //private void Awake(){  }



    public CellState GetCellState(){
        return cellState;
    }

    public void SetCellState(CellState newState){
        cellState = newState;

        switch (cellState){
            case CellState.Neutral:
                break;

            case CellState.Infected:
                OverlayCanvas.Instance.UpdateInfectedCount();
                spriteRenderer.color = Color.mediumVioletRed;
                if(spreadRoutine == null) spreadRoutine = StartCoroutine(SpeadInfectionCoroutine());
                break;

            case CellState.Tagged:
                OverlayCanvas.Instance.UpdateTaggedCount();
                spriteRenderer.color = Color.darkOrange;
                break;

            case CellState.Debris:
                OverlayCanvas.Instance.UpdateKilledCount();
                spriteRenderer.color = Color.black;
                infectionSpreadIntervallMinMax = infectionSpreadIntervallMinMax*2f;
                break;

            case CellState.Removed:
                OverlayCanvas.Instance.UpdateCleanedCount();
                if(spreadRoutine != null) StopCoroutine(spreadRoutine);
                spreadRoutine = null;
                this.gameObject.SetActive(false);
                break;
        }
    }


    private IEnumerator SpeadInfectionCoroutine(){
        while(true){
            yield return new WaitForSeconds(Random.Range(infectionSpreadIntervallMinMax.x,infectionSpreadIntervallMinMax.y));
            MapManager.Instance.SearchForCellsRadius(out List<Cell> cells, this.transform.position, infectionMaxRadius,CellState.Neutral);
            for(int i = 0; i < infectionTargetAmount; i++){
                if(cells.Count > i) cells[i].SetCellState(CellState.Infected);
            }
        }
    }




}