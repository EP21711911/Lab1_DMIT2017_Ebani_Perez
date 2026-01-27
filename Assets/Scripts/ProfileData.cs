using System.Collections.Generic;
using UnityEngine;
using System;

[System.Serializable]
public class ProfileData {

    public string playerName;
    public string vehicleType;
    public string vehicleColor;
    public float bestTime;

    public List<GhostFrame> ghostData;

}

[System.Serializable]
public class GhostFrame {
    public Vector3 position;
    public Quaternion rotation;
}
