using DG.Tweening;
using JetBrains.Annotations;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ConstructionManager : MonoBehaviour
{
    [SerializeField] private ConstructionItem constructionItem;
    [SerializeField] private List<Transform> lisPosItem;

    public List<ConstructionItem> ListConstructionItem { get; set; } = new();


    private void Start()
    {
        Init();
    }

    public void Init()
    {
        for (int i = 0; i < lisPosItem.Count; i++)
        {
            var c = Instantiate(constructionItem, gameObject.transform);
            c.gameObject.SetActive(false);
            c.Id = i;
            c.SetPosition(new Vector3(lisPosItem[i].position.x, .5f, lisPosItem[i].position.z));
            ListConstructionItem.Add(c);
        }
    }

    public void ShowConstruction(int id, DataConstruction data)
    {
        var item = GetConstructionItem(id);
        item.Init(data);
        item.Show();

        DOVirtual.DelayedCall(.15f, () =>
        {
            PlayEffect.Instance.PlayBuildDone(item.gameObject.transform.position);
        });

        DOVirtual.DelayedCall(.5f, () =>
        {
            item.ShowTomato();
        });
    }

    public void ClearDeliveryWait(int idDelivery)
    {
        var ci = ListConstructionItem.FirstOrDefault(x => x.IdDelivery == idDelivery);

        ci.IdDelivery = -1;

        GameManager.Instance.PlayDeliveryGetItem(ci);
    }
    public ConstructionItem GetConstructionItem(int id)
    {
        var obj = ListConstructionItem.FirstOrDefault(x => x.Id == id);

        obj.gameObject.SetActive(true);
        return obj;
    }
}
