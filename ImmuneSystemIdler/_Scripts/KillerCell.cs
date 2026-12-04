using System.Collections.Generic;
using UnityEngine;
    
    
public class KillerCell : MonoBehaviour
{
        
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float taggedCellsSignalRadius = 5f;
    [SerializeField] private Rigidbody2D rb;

    [SerializeField] private Cell nextTarget;

    [SerializeField] private AudioSource killAudioSource;


    private CellState cellState;

    public enum CellState{
        Moving,
        Scaning
    }



    private void ListenForSignal(){
        if(nextTarget.GetCellState() != Cell.CellState.Tagged){
            MapManager.Instance.SearchForCellsRadius(out List<Cell> cells, this.transform.position, taggedCellsSignalRadius, Cell.CellState.Tagged);
            if( cells.Count > 0 ) nextTarget = cells[0];
        }
    }

    private void GoToLocation(Cell location){
    rb.MovePosition(Vector2.MoveTowards(rb.position,location.transform.position,moveSpeed*Time.fixedDeltaTime));   
    }


    private void Update(){
        if(cellState==CellState.Scaning){
            if(nextTarget!=null){
                if(nextTarget.GetCellState() == Cell.CellState.Tagged){
                    nextTarget.SetCellState(Cell.CellState.Debris);
                    killAudioSource.Play();
                }
                nextTarget = null;
            }
            this.cellState = CellState.Moving;
        }
    }


    private void FixedUpdate(){
        if(cellState==CellState.Moving){
            if(nextTarget == null || (nextTarget.GetCellState() != Cell.CellState.Neutral && nextTarget.GetCellState() != Cell.CellState.Tagged)){
                nextTarget = MapManager.Instance.GetRandomCell();
            }
            GoToLocation(nextTarget);
            ListenForSignal();
            if(Vector2.Distance(this.transform.position,nextTarget.transform.position) < 0.2f){
                this.cellState = CellState.Scaning;
            }
        }
    }


}