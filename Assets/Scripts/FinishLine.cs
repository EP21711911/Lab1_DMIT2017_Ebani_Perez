using System;
using System.Collections;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
public class FinishLine : MonoBehaviour
{
    bool finished;

    void OnTriggerEnter(Collider other)
    {
        if (finished) return;
        if (!other.CompareTag("Player")) return;

        finished = true;

        float raceTime = RaceTimer.Instance.StopTimer();

        FindAnyObjectByType<GhostDataRecorder>().StopRecording(raceTime);

        Debug.Log($"Finished in:{raceTime} ");

        EndOfRace();
    }
    void EndOfRace()
    {
#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
    }
}
