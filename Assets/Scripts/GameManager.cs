using System.Collections.Generic;
using System.IO;
using Unity.Cinemachine;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Vehicle Prefabs")]
    public GameObject sedanPrefab;
    public GameObject suvPrefab;
    public CinemachineCamera CinemachineCameraRef;

    [Header("Color Prefabs")]
    public Material Red;
    public Material Orange;
    public Material Yellow;
    public Material Green;
    public Material Blue;
    public Material White;


    GameObject playerVehicle;
    public GameObject ghostCarPrefab;
    public Transform spawnPoint;

    private void Start()
    {
        ProfileData profile = SaveManager.instance.currentProfile;

        SpawnPlayerVehicle(profile);

        if (profile != null)
        {
            Debug.Log($"Loaded Profile {profile.playerName}");
            Debug.Log($"Loaded Profile {profile.vehicleColor}");
            Debug.Log($"Loaded Profile {profile.vehicleType}");
        }
        else
        {
            Debug.LogWarning("Profile is NUll");
        }

        //Start the race
        RaceTimer.Instance.StartTimer();
    }

    void SpawnPlayerVehicle(ProfileData profile)
    {
        if (profile == null)
        {
            Debug.LogError("Profile is NUll");
            return;
        }

        //Choose prefabType
        GameObject prefabToSpawn =
            profile.vehicleType == "SUV" ? suvPrefab : sedanPrefab;

        //Spawn car
        playerVehicle = Instantiate(prefabToSpawn, spawnPoint.position, spawnPoint.rotation);
        
        CinemachineCameraRef.Follow = playerVehicle.transform;
        CinemachineCameraRef.LookAt = playerVehicle.transform;

        //Apply color/material
        ApplyVehicleColor(playerVehicle, profile.vehicleColor);
    }

    void ApplyVehicleColor(GameObject vehicle, string colorName)
    {
        Material material = White;
        switch (colorName)
        {
            case "Red": material = Red; break;
            case "Orange": material = Orange; break;
            case "Yellow": material = Yellow; break;
            case "Green": material = Green; break;
            case "Blue": material = Blue; break;
        }

        Renderer renderer = vehicle.GetComponentInChildren<Renderer>();
        renderer.material = material;
    }
}
