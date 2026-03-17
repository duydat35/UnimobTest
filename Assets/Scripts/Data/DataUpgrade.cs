using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Data/Upgrade", order = 0)]
public class DataUpgrade : ScriptableObject
{
    [SerializeField] public int Id;
    [SerializeField] public string Name;
    [SerializeField] public string Des;
    [SerializeField] public long Price;
    [SerializeField] public int Value;
    [SerializeField] public ConstructionType ConstructionType;
    [SerializeField] public TypeUprade TypeUprade;
}

public enum TypeUprade
{
    Add = 0,
    Multi = 1,
}
