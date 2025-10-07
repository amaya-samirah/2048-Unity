using UnityEngine;

public class TileCell : MonoBehaviour
{
    // Grid tells cell what coordinates are

    public Vector2Int coordinates { get; set; }
    public Tile tile { get; set; }  // cell tracks what tile is currently on that cell

    public bool empty => tile == null;
    public bool occupied => tile != null;
}
