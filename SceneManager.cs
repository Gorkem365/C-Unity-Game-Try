using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class SceneManager : MonoBehaviour
{
    public static SceneManager Instance { get; private set; }

    public enum Location
    {
        MetroStation,
        Gym,
        Nightclub,
        Cafe,
        ArtGallery,
        DimBar
    }

    [System.Serializable]
    public class LocationData
    {
        public Location Type;
        public string SceneName;
        public GameObject EnvironmentPrefab;
        public Vector3 PlayerSpawnPoint;
        public Vector3 NPCSpawnPoint;
        public CharacterManager.CharacterType CharacterType;
    }

    public LocationData[] Locations;
    private LocationData currentLocation;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void LoadLocation(Location location)
    {
        foreach (var loc in Locations)
        {
            if (loc.Type == location)
            {
                currentLocation = loc;
                LoadScene(loc.SceneName);
                break;
            }
        }
    }

    private void LoadScene(string sceneName)
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
    }

    public void SetupLocation()
    {
        if (currentLocation != null)
        {
            // Stinger müziği: yeni mekâna girerken çal
            UIManager.Instance.PlayStingerMusic();

            // Instantiate environment
            if (currentLocation.EnvironmentPrefab != null)
            {
                Instantiate(currentLocation.EnvironmentPrefab);
            }

            // Position player
            var player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                player.transform.position = currentLocation.PlayerSpawnPoint;
            }

            // Position NPC
            var npc = GameObject.FindGameObjectWithTag("NPC");
            if (npc != null)
            {
                npc.transform.position = currentLocation.NPCSpawnPoint;
            }
        }
    }

    public Location GetCurrentLocation()
    {
        return currentLocation != null ? currentLocation.Type : Location.MetroStation;
    }

    public void TransitionToNextLocation()
    {
        // Get next location in sequence
        int currentIndex = System.Array.IndexOf(Locations, currentLocation);
        int nextIndex = (currentIndex + 1) % Locations.Length;
        LoadLocation(Locations[nextIndex].Type);
    }

    public void ReloadCurrentLocation()
    {
        if (currentLocation != null)
        {
            LoadLocation(currentLocation.Type);
        }
    }
} 