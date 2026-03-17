using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UIElements;

public abstract class Human : MonoBehaviour
{
    [SerializeField] private int iD = 0;
    [SerializeField] private AnimationController animControl;
    [SerializeField] private NavMeshAgent navMeshAgent;
    [SerializeField] private List<Transform> listPoint;
    [SerializeField] private List<GameObject> listTomato;

    public int IndexWait { get; private set; } = -1;
    private Transform _trsTarget;
    private Action _onMoveDone;

    protected StateHuman _curState;

    private bool _isMoving = false;
    private bool _isCarryItem = false;

    public int ID { get => iD; set => iD = value; }
    public List<Transform> ListPoint { get => listPoint; set => listPoint = value; }
    public List<GameObject> ListTomato { get => listTomato; set => listTomato = value; }

    private void Update()
    {
        if (_isMoving && !navMeshAgent.pathPending && navMeshAgent.remainingDistance <= navMeshAgent.stoppingDistance)
        {
            _isMoving = false;
            OnMoveDone();
        }
    }

    public virtual void Init()
    {
        animControl.SetEmpty(true);
        _isCarryItem = false;
        listTomato.ForEach(t =>
        {
            t.SetActive(false);
            t.transform.localPosition = Vector3.zero;
        });
        IndexWait = -1;

        navMeshAgent.angularSpeed = 3600f;
        navMeshAgent.acceleration = 50f;
    }

    public virtual void Clear()
    {
        animControl.SetEmpty(true);
        _isCarryItem = false;
        listTomato.ForEach(t => t.SetActive(false));
        gameObject.SetActive(false);
        IndexWait = -1;
    }

    public void SetActive(bool isActive)
    {
        gameObject.SetActive(isActive);
    }

    public void SetState(StateHuman state)
    {
        _curState = state;
    }

    public void Move(Transform target, Action onMoveDone = null)
    {
        navMeshAgent.SetDestination(target.position);
        _trsTarget = target;
        _onMoveDone = onMoveDone;

        if (!_isCarryItem)
            animControl.SetMove(true);
        else
            animControl.SetCarryMove(true);

        _isMoving = true;
    }

    public void OnMoveDone()
    {
        //if (_rotate != Vector3.zero)
        transform.rotation = _trsTarget.rotation;
        _onMoveDone?.Invoke();
        //transform.Rotate(_rotate);

        //animControl.SetCarryIdle(true);
        if (!_isCarryItem)
        {
            animControl.SetMove(false);
            animControl.SetEmpty(false);
        }
        else
            animControl.SetCarryMove(false);
    }

    public void SetCarryItem(bool isCarryItem)
    {
        _isCarryItem = isCarryItem;
    }

    public void SetPosition(Vector3 pos)
    {
        gameObject.transform.position = pos;
    }

    public void SetIndexWait(int index = -1)
    {
        IndexWait = index;
    }

    public void ShowTomato(int index)
    {
        listTomato[index].SetActive(true);
    }

}


public enum StateHuman
{
    Wait = 0,
    Get = 1,
    Quit = 2,
}
