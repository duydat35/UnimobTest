using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoxManager : MonoBehaviour
{
    [SerializeField] private BoxItem boxItem;
    [SerializeField] private List<Transform> listPosBox;

    public List<BoxItem> ListBoxItem { get; set; } = new();
    private void Start()
    {
        InitBox();
    }

    public void InitBox()
    {
        for (int i = 0; i < listPosBox.Count; i++)
        {
            var box = Instantiate(boxItem, gameObject.transform);
            box.Id = i;
            box.SetPositon(listPosBox[i]);
            box.Init(DataManager.Instance.DataConstruions[i]);

            ListBoxItem.Add(box);
        }
    }
}
