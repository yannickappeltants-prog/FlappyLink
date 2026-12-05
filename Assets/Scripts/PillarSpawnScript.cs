using UnityEngine;

public class PillarSpawnScript : MonoBehaviour
{
    private float _timer = 0.0f;
    [SerializeField] private float spawnRate = 2.0f;
    [SerializeField] private GameObject pillarPrefab;
    [SerializeField] private float spawnOffsetY = 2.0f;

    void Update()
    {
        _timer += Time.deltaTime;
        if (_timer > spawnRate)
        {
           SpawnPillar();
           _timer = 0.0f;
        }
    }

    private void SpawnPillar()
    {
        float lowestPoint = transform.position.y - spawnOffsetY;
        float highestPoint = transform.position.y + spawnOffsetY;
        Vector3 pillarPosition = new Vector3(transform.position.x, Random.Range(lowestPoint,highestPoint), 0.0f);
    
        Instantiate(pillarPrefab, pillarPosition, transform.rotation);
    }
}