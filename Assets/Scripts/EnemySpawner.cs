using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    // ===== ค่าที่ตั้งได้ =====
    [SerializeField] private Enemy[] enemyPrefabs;
    [SerializeField] private float startDelay = 1.5f;
    [SerializeField] private float minDelay = 0.4f;
    [SerializeField] private float spawnRadius = 13f;

    private float delay;
    private float timer;

    // ===== เริ่มต้น =====
    private void Start()
    {
        delay = startDelay;
        timer = delay;
    }

    // ===== นับเวลาแล้วปล่อยศัตรู =====
    private void Update()
    {
        timer -= Time.deltaTime;
        if (timer > 0f) return;

        Spawn();
        delay = Mathf.Max(minDelay, delay * 0.97f);
        timer = delay;
    }

    // ===== สุ่มชนิดและตำแหน่ง =====
    private void Spawn()
    {
        Enemy prefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
        Vector2 position = Random.insideUnitCircle.normalized * spawnRadius;
        Instantiate(prefab, position, Quaternion.identity);
    }
}
