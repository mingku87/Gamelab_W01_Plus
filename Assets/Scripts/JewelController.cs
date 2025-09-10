using System.Collections.Generic;
using UnityEngine;

public class JewelController : MapObject
{
    [SerializeField] private int stage;
    [SerializeField] private Renderer rd;
    [SerializeField] private GameObject lightHard;
    [SerializeField] private GameObject lightNormal;
    [SerializeField] private GameObject lightEasy;
    [SerializeField] private Material metHard;
    [SerializeField] private Material metNormal;
    [SerializeField] private Material metEasy;
    private Dictionary<Difficulty, Material> materials;
    private Dictionary<Difficulty, GameObject> lights;

    void Start()
    {
        materials = new() { { Difficulty.Hard, metHard }, { Difficulty.Normal, metNormal }, { Difficulty.Easy, metEasy } };
        lights = new() { { Difficulty.Hard, lightHard }, { Difficulty.Normal, lightNormal }, { Difficulty.Easy, lightEasy } };

        // if (stage > 2) return;

        // rd.material = materials[GameManager.clearDiff[stage]];
        // lights[GameManager.clearDiff[stage]].SetActive(true);
    }

    public override void ClearStage()
    {
        if (GameManager.stage != stage) return;

        rd.material = materials[GameManager.clearDiff[stage]];
        lights[GameManager.clearDiff[stage]].SetActive(true);
    }
}