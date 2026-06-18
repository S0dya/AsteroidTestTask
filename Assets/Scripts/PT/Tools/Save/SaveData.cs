using System;
using System.Collections.Generic;
using Asteroid.Datas;
using Asteroid.Datas.Level;
using Asteroid.Gameplay;
using UnityEngine.Serialization;

namespace PT.Tools.Save
{
    [Serializable]
    public class SaveData
    {
        public List<LevelData> LevelDataList;
    }
}