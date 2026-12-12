using System.Collections;
using UnityEngine;

public class Target : MonoBehaviour
{
    [SerializeField] private TargetSpawnZone _spawnZone;
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip[] _hitClips;
    [SerializeField] private MeshRenderer _meshRenderer; // 3D-рендерер вместо Sprite
    [SerializeField] private Collider _collider;         // 3D-коллайдер

    [SerializeField] private float _respawnDelay = 1f;

    private Coroutine _respawnCoroutine;

    public void OnHit()
    {
        _meshRenderer.enabled = false;
        _collider.enabled = false;
        _audioSource.PlayOneShot(_hitClips[Random.Range(0, _hitClips.Length)]);

        if (_respawnCoroutine != null) StopCoroutine(_respawnCoroutine);
        _respawnCoroutine = StartCoroutine(RespawnRoutine());
    }

    private IEnumerator RespawnRoutine()
    {
        yield return new WaitForSeconds(_respawnDelay);
        
        transform.position = _spawnZone.GetRandomPoint();
        
        _meshRenderer.enabled = true;
        _collider.enabled = true;
        _respawnCoroutine = null;
    }
}