using System.Collections.Generic;
using UnityEngine;

namespace Match3.Animation
{
    [System.Serializable]
    public class FallData
    {
        public List<Vector2Int> positions = new List<Vector2Int>();
        public List<Vector3> targetPositions = new List<Vector3>();
    }
    
    [System.Serializable]
    public class SpawnData
    {
        public List<Vector2Int> positions = new List<Vector2Int>();
    }
}