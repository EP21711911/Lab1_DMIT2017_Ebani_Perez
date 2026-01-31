using UnityEngine;
using System.Collections.Generic;
public class GhostDataRecorder : MonoBehaviour
{
    public GhostData ghostData;
    bool isRecording;
    ProfileData profile;
    private void Start()
    {
        profile = SaveManager.instance.currentProfile;
        StartRecording();
    }
    public void StopRecording(float raceTime) {
        isRecording = false;

        TryUpdateBestTime(raceTime);


        OverWriteGhostData(ghostData);
    }
    public void OverWriteGhostData(GhostData newGhost)
    {
        profile.ghostData = newGhost;
        SaveManager.instance.SaveProfiles();
    }

    public void TryUpdateBestTime(float raceTime)
    {
        if (raceTime < profile.bestTime)
        {
            profile.bestTime = raceTime;
            SaveManager.instance.SaveProfiles();
        }
    }
    public void StartRecording() { 
        isRecording = true; ghostData.ghostDataFrames.Clear(); }
    private void FixedUpdate()
    {
        if (!isRecording) return;

        Vector3 position = transform.position;
        Vector3 rotation = transform.eulerAngles;

        GhostDataFrame frame = new GhostDataFrame(position, rotation);

        ghostData.ghostDataFrames.Add(frame);
    }
}
