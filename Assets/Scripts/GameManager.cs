using UnityEngine;

public class GameManager : MonoBehaviour
{
    public int startingBots = 10;
    public int AliveCount { get; private set; }

    private void Start()
    {
        AliveCount = startingBots + 1;
        Debug.Log("PROJECT BATTLE 0.1 iniciado. Combatientes previstos: " + AliveCount);
    }

    public void RegisterElimination()
    {
        AliveCount = Mathf.Max(0, AliveCount - 1);
        Debug.Log("Quedan " + AliveCount + " combatientes.");
        if (AliveCount <= 1) Debug.Log("¡Victoria!");
    }
}