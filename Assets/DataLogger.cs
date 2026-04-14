using UnityEngine;
using System.IO;

public class DataLogger : MonoBehaviour
{
    private float timeSpent = 0f;
    private int clickCount = 0;
    public Transform player;

    void Update()
    {
        timeSpent += Time.deltaTime;

        if (Input.GetMouseButtonDown(0))
        {
            clickCount++;
        }

        LogPosition();
    }

    void LogPosition()
    {
        string path = Application.dataPath + "/data.txt";

        string data = Time.time + "," +
                      player.position.x + "," +
                      player.position.y + "," +
                      player.position.z + "\n";

        File.AppendAllText(path, data);
    }

    void OnApplicationQuit()
    {
        string summary = "Temps: " + timeSpent +
                         " Clics: " + clickCount;

        File.AppendAllText(Application.dataPath + "/summary.txt", summary);
    }
}