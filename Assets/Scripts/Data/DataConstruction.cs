using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(menuName = "Data/Construction", order = 0)]
public class DataConstruction : ScriptableObject
{
    [SerializeField] public ConstructionType Type;
    [SerializeField] public string Name;
    [SerializeField] public float TimeBuild;
    [SerializeField] public long PriceUnlock;
    [SerializeField] public List<LevelConfig> levelConfigs;



}

[Serializable]
public class LevelConfig
{
    public long Value;
    public long Price;
    public int Level;
}


public enum ConstructionType
{
    Clay = 0,
    Steel = 1,
    Wheat = 2,
    Wood = 3,

    None = 99,
    All = 999,
}
