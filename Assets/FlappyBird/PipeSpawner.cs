using UnityEngine;

/////// TEACHER! Do not implement the interfaces at first
/// You will implement them later after we start writing the RoundManager

public class PipeSpawner : MonoBehaviour, IStop, IRestart
{
    [Tooltip("The pair of pipes to spawn")]
    [SerializeField] private GameObject pipePrefab;
    [Tooltip("How far up or down the pipes can spawn from centre")]
    [SerializeField] private float pipeSpawnRange;
    [Tooltip("How long to wait between pipes")]
    [SerializeField] private float pipeSpawnDelay;

    private float pipeLastSpawnTime;

    private PipePair[] pipesInScene = new PipePair[4];
    private int pipeIndex = 0;

    #region Exclude these interface implementations at first
    public void Restart()
    {
        pipeLastSpawnTime = Time.time;

        foreach (var pipe in pipesInScene)
        {
            if (pipe == null)
            continue;
            pipe.transform.position = transform.position;
        }
    }

    public void Stop()
    {
        foreach (var pipe in pipesInScene)
        {
            if (pipe == null)
            continue;

            pipe.Stop();
        }
    }
    #endregion

    private void Update()
    {
        if (!RoundManager.Singleton.roundActive)
            return;

        if (Time.time > pipeLastSpawnTime + pipeSpawnDelay)
        {
            SpawnPipe();
        }
    }

    private void SpawnPipe()
    {
        pipeLastSpawnTime = Time.time;

        float yOffset = Random.Range(-pipeSpawnRange, pipeSpawnRange);

        if (pipesInScene[pipeIndex] == null)
            pipesInScene[pipeIndex] = Instantiate(pipePrefab, transform.position, Quaternion.identity).GetComponent<PipePair>();

        pipesInScene[pipeIndex].transform.position = transform.position + Vector3.up * yOffset;
        pipesInScene[pipeIndex].Go();

        pipeIndex++;

        if (pipeIndex == pipesInScene.Length)
            pipeIndex = 0;
    }
}
