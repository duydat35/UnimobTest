using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class ClickObject : MonoBehaviour
{
    public UnityEvent onClick;
    public UnityEvent onOver;
    public UnityEvent onExit;

    private int _uILayer = -1;
    private bool _isOverButton;
    public bool IsOverButton => _isOverButton;

    public void ResetData()
    {
        _isOverButton = false;
    }

    public bool interactable { get; set; } = true;
    private Vector3 _lastPointerDown = Vector3.zero;

    private void OnMouseDown()
    {
        _lastPointerDown = Input.mousePosition;
    }
    private void OnMouseUp()
    {
        var pointerUp = Input.mousePosition;
        if (Vector3.Distance(_lastPointerDown, pointerUp) > 10) return;
        if (IsPointerOverUIElement()) return;
        if (!interactable) return;
        onClick.Invoke();
    }


    private void OnMouseExit()
    {
        onExit?.Invoke();
        _isOverButton = false;
    }
    private void OnMouseOver()
    {
        if (interactable)
        {
            onOver?.Invoke();
            _isOverButton = true;
        }
    }


    public bool IsPointerOverUIElement()
    {
        if (_uILayer == -1)
        {
            _uILayer = LayerMask.NameToLayer("UI");
        }

        return IsPointerOverUIElement(GetEventSystemRaycastResults());
    }

    private bool IsPointerOverUIElement(List<RaycastResult> eventSystemRaysastResults)
    {
        for (int index = 0; index < eventSystemRaysastResults.Count; index++)
        {
            RaycastResult curRaysastResult = eventSystemRaysastResults[index];
            if (curRaysastResult.gameObject.layer == _uILayer)
            {
                return true;
            }
        }

        return false;
    }

    private static List<RaycastResult> GetEventSystemRaycastResults()
    {
        PointerEventData eventData = new PointerEventData(EventSystem.current);
        eventData.position = Input.mousePosition;
        List<RaycastResult> raysastResults = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, raysastResults);
        return raysastResults;
    }
}
