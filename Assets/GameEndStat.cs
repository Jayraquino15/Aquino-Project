using TMPro;
using UnityEngine;

public class GameEndStats : MonoBehaviour
{
    public TextMeshProUGUI Stats1;
    public TextMeshProUGUI Stats2;

    private float time = 0f;
    private int killed = 0;

    // Optional: Wave tracking
    public int currentWavenumber = 1;
    public int maxWavenumber = 5;

    void Awake()
    {
        time = 0f;
        killed = 0;
        currentWavenumber = 1;
    }

    void Update()
    {
        time += Time.deltaTime;
    }

    public void AddKill()
    {
        killed++;
    }

    public void WaveStat(int i, int j)
    {
        currentWavenumber = i;
        maxWavenumber = j;
    }

    public void UpdateStat()
    {
        Stats1.text = $"{time}\n{killed}\nEasy\n{currentWavenumber}/{maxWavenumber}";
        Stats2.text = $"{time}\n{killed}\nEasy\n{currentWavenumber}/{maxWavenumber}";
    }
}
