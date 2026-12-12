using UnityEngine;

public class TargetSpawnZone : MonoBehaviour
{
    [SerializeField] private Vector3 _zoneSize = new Vector3(8f, 4f, 0.1f); // X, Y, Z размеры

    public Vector3 GetRandomPoint()
    {
        float randomX = Random.Range(-_zoneSize.x / 2f, _zoneSize.x / 2f);
        float randomY = Random.Range(-_zoneSize.y / 2f, _zoneSize.y / 2f);
        float randomZ = Random.Range(-_zoneSize.z / 2f, _zoneSize.z / 2f);
        return transform.position + new Vector3(randomX, randomY, randomZ);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(transform.position, _zoneSize); // Рисует 3D-куб в окне Scene
    }
}