using UnityEngine;

// Scriptable object
[CreateAssetMenu(menuName = "Tile State")]

// Will define what background/text color a tile has
public class TileState : MonoBehaviour
{
    public Color backgroundColor;
    public Color textColor;
}
