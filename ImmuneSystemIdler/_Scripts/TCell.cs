using System.Collections.Generic;
using TMPro;
using UnityEngine;



public class TCell : MonoBehaviour
{
    
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float scanDuration = 5f;
    [SerializeField] private float infectedCellsSignalRadius = 10f;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private SpriteRenderer scannerSprite;
    [SerializeField] private TextMeshProUGUI text;

    [SerializeField] private AudioSource scanAudioSource;
    [SerializeField] private AudioSource tagAudioSource;


    private float scanStartTime = 0f;

    private Cell nextTarget;

    private CellState cellState;

    public enum CellState{
        Moving,
        Scaning
    }

    public void SetScanDuration(float scanDuration){
        this.scanDuration = scanDuration;
    }

    private void ListenForSignal(){
        if(nextTarget.GetCellState() != Cell.CellState.Infected){
            MapManager.Instance.SearchForCellsRadius(out List<Cell> cells, this.transform.position, infectedCellsSignalRadius, Cell.CellState.Infected);
            if( cells.Count > 0 ) nextTarget = cells[0];
        }
    }

    private void GoToLocation(Cell location){
    rb.MovePosition(Vector2.MoveTowards(rb.position,location.transform.position,moveSpeed*Time.fixedDeltaTime));   
    }


    private void Scanner(){
        if (cellState != CellState.Scaning) return;
        scanStartTime -= Time.deltaTime;
        text.text = scanStartTime.ToString("F1");
        if (scanStartTime > 0f) return;
        if (nextTarget != null && nextTarget.GetCellState() == Cell.CellState.Infected){
            nextTarget.SetCellState(Cell.CellState.Tagged);
            scanAudioSource.Stop();
            tagAudioSource.Play();
        }
        nextTarget = null;
        cellState = CellState.Moving;
        scannerSprite.enabled = false;
        scanAudioSource.Stop();
        text.enabled = false;
    }

    private void Update(){
        Scanner();
    }


    private void FixedUpdate(){
        if(cellState==CellState.Moving){
            if(nextTarget == null || (nextTarget.GetCellState() != Cell.CellState.Neutral && nextTarget.GetCellState() != Cell.CellState.Infected)){
                nextTarget = MapManager.Instance.GetRandomCell();
            }
            GoToLocation(nextTarget);
            ListenForSignal();
            if(Vector2.Distance(this.transform.position,nextTarget.transform.position) < 0.2f){
                scanStartTime = scanDuration;
                text.text = scanStartTime.ToString("F1");
                text.enabled = true;
                this.cellState = CellState.Scaning;
                scannerSprite.enabled = true;
                scanAudioSource.Play();
            }
        }
    }


}