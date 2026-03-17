using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

public class CustomerManager : MonoBehaviour
{
    [SerializeField] private Customer customer;

    [SerializeField] private Transform posInit;
    [SerializeField] private Transform posEnd;
    [SerializeField] private List<Transform> posWait;

    private List<Customer> _listPoolCustomer = new();
    private List<Customer> _listCustomer = new();

    //public Queue<Customer>

    public void Start()
    {

    }

    public void PlayOrder(int indexPosWait)
    {
        var cus = GetCustomer();

        cus.Init();
        cus.SetIndexWait(indexPosWait);
        cus.SetPosition(posInit.position);
        cus.SetCarryItem(false);
        cus.Move(posWait[indexPosWait], () =>
        {
            GameManager.Instance.QueueIndexWait.Enqueue(indexPosWait);
            GameManager.Instance.CheckCustomerWait();
        });

        _listCustomer.Add(cus);
    }

    public void PlayQuit(int indexPosWait)
    {
        var cus = GetCustomer(indexPosWait);

        cus.SetCarryItem(true);
        cus.Move(posEnd, () =>
        {
            cus.SetCarryItem(false);
            cus.Clear();
        });
    }

    public Customer GetCustomer(int indexPosWait)
    {
        return _listCustomer.FirstOrDefault(x => x.IndexWait == indexPosWait);
    }

    public Customer GetCustomer()
    {
        var obj = _listPoolCustomer.FirstOrDefault(x => !x.gameObject.activeSelf);

        if (obj == null || obj == default)
        {
            obj = Instantiate(customer, transform);
            _listPoolCustomer.Add(obj);
        }

        obj.SetActive(true);
        return obj;
    }
}
