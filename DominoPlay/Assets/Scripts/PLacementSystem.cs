using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlacementSystem : MonoBehaviour
{
    [SerializeField] private GameObject mouseIndicator, cellIndicator;
    [SerializeField] private InputManager inputManager;
    [SerializeField] private Grid grid;
    [SerializeField] private GameObject tilePrefab;   // <– Prefab om te plaatsen

    void Update()
    {
        // 1. Bereken mouse positie
        Vector3 mousePosition = inputManager.GetSelectedMapPosition();
        Vector3Int gridPosition = grid.WorldToCell(mousePosition);

        // 2. Update indicators
        mouseIndicator.transform.position = mousePosition;
        cellIndicator.transform.position = grid.CellToWorld(gridPosition);

        // 3. Check op klikken
        if (Input.GetMouseButtonDown(0))
        {
            PlaceTile(gridPosition);
        }
    }

    private void PlaceTile(Vector3Int gridPosition)
    {
        Vector3 placePosition = grid.CellToWorld(gridPosition);

        Instantiate(tilePrefab, placePosition, Quaternion.Euler(0, 180, 0));
    }
}
