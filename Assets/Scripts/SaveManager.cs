using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using System.IO;

public class SaveManager : MonoBehaviour
{
    //One instance thing that can be changed anywhere and it isn't affected by reloading scenes (Ez for saving and such)
    public static SaveManager instance;

    //Save stuff later
    string savePath; 

    private void Awake() //First thing that executes
    {
        //Instace is created and if null then whatever is inside the class it becomes itself, else die
        if (instance == null)
        {
            instance = this;
            //Don't destroy the object because we are gonna need this whole thing for sharing data and then saving it
            DontDestroyOnLoad(gameObject);
            //Path given by instructor
            savePath = Application.persistentDataPath + "/profiles.json";
            LoadProfiles();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    //All profiles list
    public List<ProfileData> profiles = new List<ProfileData>();

    // Ez reference
    public ProfileData currentProfile;

    //To keep track of times
    public List<float> leaderboardTimes = new List<float>();


    [System.Serializable]
    public class ProfileListWrapper {
        public List<ProfileData> profiles;
    }


    public void SaveProfiles()
    {
        string json = JsonUtility.ToJson(new ProfileListWrapper { profiles = profiles }, true);
    }

    public void LoadProfiles()
    {
        if (File.Exists(savePath))
        {
            string json = File.ReadAllText(savePath);
            profiles = JsonUtility.FromJson<ProfileListWrapper>(json).profiles;
        }
    }

}
