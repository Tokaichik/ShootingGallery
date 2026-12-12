using UnityEngine;
using UnityEngine.EventSystems;

public class Shooter : MonoBehaviour
{
    [SerializeField] private LayerMask _targetLayerMask;
    [SerializeField] private AudioSource _sfxSource;
    [SerializeField] private AudioClip _missClip;
    [SerializeField] private Round _round; 

    private void Update()
    {
        
        if (Input.GetMouseButtonDown(0) && !EventSystem.current.IsPointerOverGameObject())
        {
            
            if (_round.CanShoot) 
            {
                Shoot();
            }
        }
    }

    private void Shoot()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        bool isHit = false;

        if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, _targetLayerMask))
        {
            Target target = hit.collider.GetComponent<Target>();
            if (target != null)
            {
                target.OnHit();
                _round.AddScore(); 
                isHit = true;
            }
        }
        
        if (!isHit)
        {
            _sfxSource.PlayOneShot(_missClip); 
        }

        _round.RegisterShot(isHit); 
    }
}