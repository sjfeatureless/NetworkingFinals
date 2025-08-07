using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using Newtonsoft.Json;

public class ServerManager : MonoBehaviour
{
    private string serverUrl = "http://localhost:7047/data"; // JSON Server endpoint
    public PlayerData playerData;

    // Configurable fields for ModifyPlayerData
    public string newPlayerName = "UpdatedPlayer";
    public int newPlayerHealth = 100;
    public int scoreIncrement = 300;
    public Vector3 newPlayerPosition = new Vector3(3.2f, 3.0f, 3.5f);

    void Start()
    {
        StartCoroutine(GetPlayerData());
    }

    public IEnumerator GetPlayerData()
    {
        Debug.Log("Attempting to connect to: " + serverUrl);
        UnityWebRequest request = UnityWebRequest.Get(serverUrl);
        request.downloadHandler = new DownloadHandlerBuffer();

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            string json = request.downloadHandler.text;
            Debug.Log("Raw JSON Response:\n" + json);
            try
            {
                PlayerDataWrapper wrapper = JsonConvert.DeserializeObject<PlayerDataWrapper>(json);
                playerData = wrapper.data;
                Debug.Log("Parsed Player Name: " + playerData.PlayerName);
                Debug.Log("Parsed Score: " + playerData.Score);
            }
            catch (System.Exception e)
            {
                Debug.LogError("JSON Parse Error: " + e.Message);
            }
        }
        else
        {
            Debug.LogError($"GET Error: {request.error} | Result: {request.result} | Response Code: {request.responseCode}");
        }
    }

    public void UpdateDataToServer()
    {
        StartCoroutine(PostPlayerData());
    }

    public IEnumerator PostPlayerData()
    {
        var wrapper = new { data = playerData };
        string json = JsonConvert.SerializeObject(wrapper);
        Debug.Log("Sending JSON: " + json);
        byte[] jsonToSend = new System.Text.UTF8Encoding().GetBytes(json);

        UnityWebRequest request = new UnityWebRequest(serverUrl, "PUT");
        request.uploadHandler = new UploadHandlerRaw(jsonToSend);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            Debug.Log("Data Updated Successfully");
        }
        else
        {
            Debug.LogError($"PUT Error: {request.error} | Response Code: {request.responseCode} | Response Text: {request.downloadHandler.text}");
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            ModifyPlayerData();
        }
    }

    public void ModifyPlayerData()
    {
        playerData.PlayerName = newPlayerName;
        playerData.PlayerHealth = newPlayerHealth;
        playerData.Score += scoreIncrement;
        playerData.PlayerPosition = new PlayerPosition { x = newPlayerPosition.x, y = newPlayerPosition.y, z = newPlayerPosition.z };

        Debug.Log("Modified: " + playerData.PlayerName);
        Debug.Log("Modified: " + playerData.Score);
        Debug.Log("Modified Pos: " + playerData.PlayerPosition.x);

        StartCoroutine(PostPlayerData());
        StartCoroutine(ReFetchAfterDelay());
    }

    private IEnumerator ReFetchAfterDelay()
    {
        yield return new WaitForSeconds(2f);
        StartCoroutine(GetPlayerData());
    }
}

[System.Serializable]
public class PlayerDataWrapper
{
    public PlayerData data;
}