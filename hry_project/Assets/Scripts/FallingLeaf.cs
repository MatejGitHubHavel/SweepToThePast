using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Unity.VisualScripting;

public class FallingLeaf : WithSavableLoadableState
{
    public Sprite LeafFase1;
    public Sprite LeafFase2;
    public Sprite LeafFase3;
    private int phase; 

    public Vector2 phase2PosOffset;
    public Vector2 phase3PosOffset;

    private Vector2 phase1Pos;
    private Vector2 phase2Pos;
    private Vector2 phase3Pos;

    public LevelTimeTravel levelTT;
    public bool inPresent = false;

    private void Start() {
        // Debug.Log("bbb");
        base.Start();
        
        phase = 1;
        phase1Pos = transform.position;
        phase2Pos = new Vector2(phase1Pos.x + phase2PosOffset.x , phase1Pos.y + phase2PosOffset.y);
        phase3Pos = new Vector2(phase1Pos.x  + phase3PosOffset.x, phase1Pos.y + phase3PosOffset.y);
        inPresent = levelTT.inPresent;
    }

    // Update is called once per frame
    void Update()
    {
        inPresent = levelTT.inPresent;
        if (inPresent && this.gameObject.GetComponent<SpriteRenderer>().enabled)
        {
            if (phase == 1) {
                this.gameObject.GetComponent<SpriteRenderer>().sprite = LeafFase1;
                this.gameObject.GetComponent<Collider2D>().enabled = true;
                transform.position = phase1Pos;
            } else if (phase == 2) {
                this.gameObject.GetComponent<SpriteRenderer>().sprite = LeafFase2;
                this.gameObject.GetComponent<Collider2D>().enabled = true;
                transform.position = phase2Pos;
            } else{
                this.gameObject.GetComponent<SpriteRenderer>().sprite = LeafFase3;
                this.gameObject.GetComponent<Collider2D>().enabled = false;
                transform.position = phase3Pos;
            }
        }
        else
        {
            this.gameObject.GetComponent<Collider2D>().enabled = false;
        }
    }

    void OnCollisionEnter2D(Collision2D collision) {
        foreach (ContactPoint2D contact in collision.contacts) {
            Debug.Log(contact.normal.y);
            if (contact.normal.y < 0f) { 
                if (collision.gameObject.CompareTag("Player")) {
                    if (phase == 1) {
                        // Debug.Log(contact.normal.y);
                        Debug.Log("kolize");
                        phase = 2;
                        Invoke(nameof(ChangePhaseTo2), 1.6f); 
                    }
                }
            }
        }
    }

    void ChangePhaseTo2()
    {
        Debug.Log("phase 2");
        phase = 2;
        Invoke(nameof(ChangePhaseTo3), 0.6f);
    }

    void ChangePhaseTo3()
    {
        Debug.Log("phase 3");
        phase = 3;
        Invoke(nameof(ChangePhaseTo1), 4.0f);
    }

    void ChangePhaseTo1()
    {
        Debug.Log("phase 1");
        phase = 1;
    }

    protected override void SaveCurrentState()
    {
    }

    protected override void LoadSavedState()
    {
        CancelInvoke();
        phase = 1;
        this.gameObject.GetComponent<SpriteRenderer>().sprite = LeafFase1;
        this.gameObject.GetComponent<Collider2D>().enabled = true;
        Debug.Log("leaf renewed");
    }
}
