using System.Collections.Generic;
using UnityEngine;

public class AmmoView : MonoBehaviour
{
    [SerializeField] private GameObject _ammoIconPrefab;
    [SerializeField] private Transform _container;

    private List<GameObject> _icons = new List<GameObject>();

    public void UpdateAmmo(int ammoCount)
    {
        foreach (var icon in _icons) Destroy(icon);
        _icons.Clear();

        for (int i = 0; i < ammoCount; i++)
        {
            GameObject newIcon = Instantiate(_ammoIconPrefab, _container);
            _icons.Add(newIcon);
        }
    }
}