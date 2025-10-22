using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class MothDNA : MonoBehaviour
{
    // genes de cor
    public float r;
    public float g;
    public float b;
    bool dead = false;
    public float timeToDie = 0;
    SpriteRenderer sRenderer;
    Collider2D sCollider;

    void OnMouseDown()
    {
        dead = true;
        timeToDie = MothPopulationManager.elapsed; // usar o relógio das mariposas
        Debug.Log("Dead at: " + timeToDie);
        sRenderer.enabled = false;
        sCollider.enabled = false;
    }

    // Start is called before the first frame update
    void Start()
    {
        sRenderer = GetComponent<SpriteRenderer>();
        sCollider = GetComponent<Collider2D>();
        sRenderer.color = new Color(r, g, b);
    }

    // Update is called once per frame
    void Update()
    {
        // comportamento por frame (se necessário)
    }
}
