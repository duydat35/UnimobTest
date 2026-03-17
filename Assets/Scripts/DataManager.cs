using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class DataManager : Singleton<DataManager>
{
    [SerializeField] private List<DataConstruction> dataConstruions;

    [SerializeField] private List<DataUpgrade> dataUpgrades;

    public DataUser DataUser = new();

    public List<DataConstruction> DataConstruions { get => dataConstruions; set => dataConstruions = value; }
    public List<DataUpgrade> DataUpgrades { get => dataUpgrades; set => dataUpgrades = value; }

    public void Start()
    {
        Init();
    }

    private void Init()
    {
        DataUser.UpgradeValue[ConstructionType.Wheat] = 1;
        DataUser.UpgradeValue[ConstructionType.Clay] = 1;
        DataUser.UpgradeValue[ConstructionType.Wood] = 1;
        DataUser.UpgradeValue[ConstructionType.Steel] = 1;
    }

    public DataConstruction GetDataConsturion(ConstructionType type)
    {
        return dataConstruions.FirstOrDefault(x => x.Type == type);
    }

    public long GetConstructionValue(ConstructionType type)
    {
        var c = dataConstruions.FirstOrDefault(x => x.Type == type);

        if (!DataUser.LevelConstruction.ContainsKey(type))
            DataUser.LevelConstruction[type] = 1;

        var curLevel = DataUser.LevelConstruction[type];
        var lc = c.levelConfigs.FirstOrDefault(x => x.Level == curLevel);

        return lc.Value * DataUser.UpgradeValue[type];
    }

    public long GetConstructionPrice(ConstructionType type)
    {
        var c = dataConstruions.FirstOrDefault(x => x.Type == type);

        if (!DataUser.LevelConstruction.ContainsKey(type))
            DataUser.LevelConstruction[type] = 1;

        var curLevel = DataUser.LevelConstruction[type];
        var lc = c.levelConfigs.FirstOrDefault(x => x.Level == curLevel);

        return lc.Price;
    }

    public int GetCurrentLevel(ConstructionType type)
    {
        var c = dataConstruions.FirstOrDefault(x => x.Type == type);

        if (!DataUser.LevelConstruction.ContainsKey(type))
            DataUser.LevelConstruction[type] = 1;

        return DataUser.LevelConstruction[type];
    }


    public List<DataUpgrade> GetAvilabeDataUpgrade()
    {
        HashSet<int> upgradedSet = new HashSet<int>(DataUser.ListIdUpgraded);

        List<DataUpgrade> result = new();

        foreach (var data in dataUpgrades)
        {
            if (!upgradedSet.Contains(data.Id))
            {
                result.Add(data);
            }
        }

        result = result.OrderByDescending(x => x.Id).ToList();

        return result;
    }

    public void AddValueUpgrade(ConstructionType type, int valueAdd)
    {
        if (!DataUser.UpgradeValue.ContainsKey(type))
        {
            DataUser.UpgradeValue[type] = 1;
        }

        DataUser.UpgradeValue[type] *= valueAdd;

    }

    public void AddCoin(long coin)
    {
        DataUser.Coin += coin;

        EventManager.Instance.Notify(EventName.UPDATE_COIN);
    }

}
