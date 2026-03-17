using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PoolManager : Singleton<PoolManager>
{
    [SerializeField] private Transform contentTomato;
    [SerializeField] private GameObject objTomato;

    private List<GameObject> _poolTomato = new();

    public GameObject GetTomato()
    {
        var obj = _poolTomato.FirstOrDefault(x => !x.gameObject.activeSelf);

        if (obj == null || obj == default)
        {
            obj = Instantiate(objTomato, contentTomato);
            _poolTomato.Add(obj);
        }

        obj.SetActive(true);
        return obj;
    }
}
