using System;

[Serializable]
public class DataItem
{
    public string id;
    public string name;
    public Data data;
}

[Serializable]
public class Data
{
    public string info;
}
