using System;
using UnityEngine;

namespace RainingPug.Movement
{
    [Serializable]
    public struct MovableConfig
    {
        public float movePower;
        public float airMoveCoef;
        
        public float jumpPower;
        public float jumpInterval;
        
        public float groundRadius;
    }
}