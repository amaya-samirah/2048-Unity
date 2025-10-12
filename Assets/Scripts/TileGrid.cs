using UnityEngine;

public class TileGrid : MonoBehaviour
{
    // Track row, cells in grid
    public TileRow[] rows { get; private set; }
    public TileCell[] cells { get; private set; }

    // To determine size of grid
    public int size => cells.Length;
    public int height => rows.Length;
    public int width => size / height;

    private void Awake()
    {
        rows = GetComponentsInChildren<TileRow>();
        cells = GetComponentsInChildren<TileCell>();
    }

    // Unity calls automatically very 1st script this is running
    private void Start()
    {
        // Assign cells
        for (int y = 0; y < rows.Length; y++)
        {
            for (int x = 0; x < rows[y].cells.Length; x++)
            {
                rows[y].cells[x].coordinates = new Vector2Int(x, y);
            }
        }
    }

    // Get specific cell
    public TileCell GetCell(int x, int y)
    {
        // Check bounds
        if (x >= 0 && x < width && y >= 0 && y < height)
        {
            return rows[y].cells[x];
        }
        else
        {
            return null;
        }
    }

    public TileCell GetCell(Vector2Int coordinates)
    {
        return GetCell(coordinates.x, coordinates.y);
    }

    public TileCell GetAdjacentCell(TileCell cell, Vector2Int direction)
    {
        Vector2Int coordinates = cell.coordinates;
        coordinates.x += direction.x;
        coordinates.y -= direction.y;

        return GetCell(coordinates);
    }

    // Get a random tile with no number (so can spawn another tile there)
    public TileCell GetRandomEmptyCell()
    {
        int index = Random.Range(0, cells.Length);
        int startIndex = index;

        while (cells[index].occupied)
        {
            index++;

            // Check bounds
            if (index >= cells.Length)
            {
                index = 0;
            }

            if (index == startIndex)
            {
                return null;
            }
        }

        return cells[index];
    }
}
