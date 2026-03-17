using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIIcon : MonoBehaviour
{
    [SerializeField] private List<Sprite> spIcon;

    public Sprite GetIcon(ConstructionType type)
    {
        return type switch
        {
            ConstructionType.Clay => spIcon[0],
            ConstructionType.Steel => spIcon[1],
            ConstructionType.Wheat => spIcon[2],
            ConstructionType.Wood => spIcon[3],
            ConstructionType.All => spIcon[4],
            ConstructionType.None => spIcon[5],
            _ => spIcon[0]
        };
    }
}
