using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [SerializeField] private BoxManager boxManager;
    [SerializeField] private ConstructionManager constructionManager;
    [SerializeField] private CustomerManager customerManager;
    [SerializeField] private DeliveryManager deliveryManager;

    private List<int> _availableIndex = new();

    public Queue<int> QueueIndexWait { get; set; } = new();
    public Queue<int> QueueDelivery { get; set; } = new();
    public CustomerManager CustomerManager { get => customerManager; set => customerManager = value; }

    private void Awake()
    {
        Instance = this;

        _availableIndex = new() { 0, 1, 2, 3 };
    }

    public void Start()
    {
        AddCustomer();
    }

    public void AddCustomer()
    {
        var indexWait = GetRandomIndexPos();
        customerManager.PlayOrder(indexWait);
    }

    public void AddCustomer(int count)
    {
        for (int i = 0; i < count; i++)
        {
            AddCustomer();
        }
    }

    public void ClearTransition(int idDeliver, int indexPosWait)
    {
        customerManager.PlayQuit(indexPosWait);
        deliveryManager.PlayQuit(idDeliver);
        FreeIndexPos(indexPosWait);

        AddCustomer();
    }

    public void PlayDeliveryGetItem(ConstructionItem item)
    {
        if (item.IdDelivery == -1)
        {
            deliveryManager.PlayGetItem(item);
        }
    }

    public void ShowConstruction(int id, DataConstruction data)
    {
        constructionManager.ShowConstruction(id, data);
    }

    public void CheckCustomerWait()
    {
        if (QueueIndexWait.Count <= 0) return;
        if (QueueDelivery.Count <= 0) return;

        int indexWait = QueueIndexWait.Dequeue();

        var idDelivery = QueueDelivery.Dequeue();

        deliveryManager.PlayMoveDevilery(idDelivery, indexWait);
        constructionManager.ClearDeliveryWait(idDelivery);
    }

    public int GetRandomIndexPos()
    {
        if (_availableIndex.Count == 0)
        {
            return -1;
        }

        int index = Random.Range(0, _availableIndex.Count);
        int i = _availableIndex[index];

        _availableIndex.RemoveAt(index);

        return i;
    }

    public void FreeIndexPos(int index)
    {
        if (!_availableIndex.Contains(index))
        {
            _availableIndex.Add(index);
        }
    }
}

public enum Type
{
    tomato = 0,
    stone = 1,
}
