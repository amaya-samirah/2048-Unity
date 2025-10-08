using UnityEngine;

public class TileRow : MonoBehaviour
{
    // Tiles in the row
    public TileCell[] cells { get; private set; }

    private void Awake()
    {
        cells = GetComponentsInChildren<TileCell>();
    }
}
