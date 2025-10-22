using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class MothPopulationManager : MonoBehaviour
{
    public GameObject mothPrefab;
    public int populationSize = 10;
    List<GameObject> population = new List<GameObject>();
    public static float elapsed = 0f;
    [SerializeField] int trialTime = 10;
    int generation = 1;

    GUIStyle guiStyle = new GUIStyle();
    void OnGUI()
    {
        guiStyle.fontSize = 25;
        guiStyle.normal.textColor = Color.white;
        GUI.Label(new Rect(Screen.width / 2 - 120, 50, 320, 30), "Moth Generation: " + generation, guiStyle);
        GUI.Label(new Rect(Screen.width / 2 - 120, 90, 320, 30), "Time: " + (int)elapsed, guiStyle);
        GUI.Label(new Rect(Screen.width / 2 - 120, 130, 320, 30), "Alive: " + AliveCount(), guiStyle);
    }

    void Start()
    {
        for (int i = 0; i < populationSize; i++)
        {
            Vector3 pos = new Vector3(Random.Range(-8f, 8f), Random.Range(-3.5f, 4f), 0f);
            GameObject go = Instantiate(mothPrefab, pos, Quaternion.identity);
            var dna = go.GetComponent<MothDNA>();
            dna.r = Random.Range(0f, 1f);
            dna.g = Random.Range(0f, 1f);
            dna.b = Random.Range(0f, 1f);
            population.Add(go);
        }
    }

    GameObject Breed(GameObject parent1, GameObject parent2)
    {
        Vector3 pos = new Vector3(Random.Range(-8f, 8f), Random.Range(-3.5f, 4.5f), 0f);
        GameObject offspring = Instantiate(mothPrefab, pos, Quaternion.identity);
        var dna1 = parent1.GetComponent<MothDNA>();
        var dna2 = parent2.GetComponent<MothDNA>();

        var child = offspring.GetComponent<MothDNA>();
        child.r = Random.Range(0, 10) < 5 ? dna1.r : dna2.r;
        child.g = Random.Range(0, 10) < 5 ? dna1.g : dna2.g;
        child.b = Random.Range(0, 10) < 5 ? dna1.b : dna2.b;

        return offspring;
    }

    void BreedNewPopulation()
    {
        var sortedList = population.OrderBy(o => o.GetComponent<MothDNA>().timeToDie).ToList();
        population.Clear();

        for (int i = (int)(sortedList.Count / 2.0f) - 1; i < sortedList.Count - 1; i++)
        {
            population.Add(Breed(sortedList[i], sortedList[i + 1]));
            population.Add(Breed(sortedList[i + 1], sortedList[i]));
        }

        for (int i = 0; i < sortedList.Count; i++)
        {
            Destroy(sortedList[i]);
        }
        generation++;
    }

    int AliveCount()
    {
        int count = 0;
        foreach (var go in population)
        {
            if (go == null) continue;
            var col = go.GetComponent<Collider2D>();
            if (col != null && col.enabled) count++;
        }
        return count;
    }

    void Update()
    {
        elapsed += Time.deltaTime;
        // Nova geração quando todas as mariposas forem clicadas (collider desabilitado)
        if (population.Count > 0 && AliveCount() == 0)
        {
            BreedNewPopulation();
            elapsed = 0f;
        }
    }
}
