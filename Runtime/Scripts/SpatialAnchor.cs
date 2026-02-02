using System;
using UnityEngine;

namespace SpatialOS
{
    [Serializable]
    public class SpatialAnchor
    {
        public string anchor_id;
        public string type;
        
        // Position
        public float px, py, pz;
        
        // Rotation (Quaternion)
        public float qx, qy, qz, qw;
        
        public string payload;

        public Vector3 Position => new Vector3(px, py, pz);
        public Quaternion Rotation => new Quaternion(qx, qy, qz, qw);
    }
}
