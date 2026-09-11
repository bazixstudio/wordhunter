using System;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class DataKeeper
{
    public LevelSavaData levelSavaData;
    public DataKeeper Clone() =>
        new()
        {
            levelSavaData = levelSavaData,
        };
}
