using System.Collections.Generic;

public class DataUser
{
    public long Coin = 0;
    public long Gem = 0;
    public Dictionary<ConstructionType, int> LevelConstruction = new();
    public List<int> ListIdUpgraded = new();
    public Dictionary<ConstructionType, int> UpgradeValue = new();
}