using JetBrains.Annotations;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class DeliveryManager : MonoBehaviour
{
    [SerializeField] private Delivery delivery;

    [SerializeField] private Transform posInit;
    [SerializeField] private Transform posEnd;
    [SerializeField] private List<Transform> posDevivery;

    private List<Delivery> _listPoolDelivery = new();
    private List<Delivery> _listDelivery = new();
    int _idDelivery = 0;

    public void PlayGetItem(ConstructionItem constructionItem)
    {
        var del = GetDelivery();

        del.ID = _idDelivery;
        del.Init();
        del.SetPosition(posInit.position);
        del.Move(constructionItem.PosWait, () =>
        {
            constructionItem.PlayMoveTomato(del);
            del.SetValue(constructionItem.Data);
            GameManager.Instance.QueueDelivery.Enqueue(del.ID);
        });


        constructionItem.IdDelivery = del.ID;

        _idDelivery++;
        _listDelivery.Add(del);
    }

    public void PlayMoveDevilery(int id, int indexPosWait)
    {
        Debug.Log("PlayMoveDevilery: " + id + "indexPosWait: " + indexPosWait);
        var del = GetDelivery(id);

        del.SetCarryItem(true);
        del.Move(posDevivery[indexPosWait], () =>
        {
            del.PlayMoveTomato(GameManager.Instance.CustomerManager.GetCustomer(indexPosWait));
        });
    }

    public void PlayQuit(int ID)
    {
        var del = GetDelivery(ID);

        del.SetCarryItem(true);
        del.Move(posEnd, () =>
        {
            del.SetCarryItem(false);
            del.Clear();
        });
    }

    public Delivery GetDelivery(int Id)
    {
        return _listDelivery.FirstOrDefault(x => x.ID == Id);
    }

    public Delivery GetDelivery()
    {
        var obj = _listPoolDelivery.FirstOrDefault(x => !x.gameObject.activeSelf);

        if (obj == null || obj == default)
        {
            obj = Instantiate(delivery, transform);
            _listPoolDelivery.Add(obj);
        }

        obj.SetActive(true);
        return obj;
    }
}
