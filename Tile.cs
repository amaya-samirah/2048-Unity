using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Tile : MonoBehaviour
{
    public TileState state { get; private set; }
    public TileCell cell { get; private set; }
    public int number { get; private set; }
    public bool locked { get; set; }

    private Image background;
    private TextMeshProUGUI text;

    private void Awake()
    {
        background = GetComponent<Image>();
        text = GetComponentInChildren<TextMeshProUGUI>();
    }

    // Sets the "state" of the tile to whatever number it is
    public void SetState(TileState state, int number)
    {
        this.state = state;
        this.number = number;

        // Update background & text
        background.color = state.backgroundColor;
        text.color = state.textColor;
        text.text = number.ToString();  // the tiles have the number on them
    }

    // Creates a tile at a certain cell
    public void CreateTile(TileCell cell)
    {
        // Check to make sure not already tile there
        if (this.cell != null)
        {
            this.cell.tile = null;
        }

        this.cell = cell;
        this.cell.tile = this;

        transform.position = cell.transform.position;
    }

    // Moves tile to certian cell
    public void MoveTo(TileCell cell)
    {
        if (this.cell != null)
        {
            this.cell.tile = null;
        }

        this.cell = cell;
        this.cell.tile = this;

        // Animate movement
        StartCoroutine(Animate(cell.transform.position, false));
    }

    // Merges tile with another cell if they have the same number
    public void Merge(TileCell cell)
    {
        if (this.cell != null)
        {
            this.cell.tile = null;
        }

        this.cell = null;
        cell.tile.locked = true;  // can't merge with a tile more than once

        StartCoroutine(Animate(cell.transform.position, true));
    }

    // Animates the tile moving to a new cell
    private IEnumerator Animate(Vector3 toPosition, bool merging)
    {
        float timeElapsed = 0f;
        float duration = 0.1f;

        Vector3 fromPosition = transform.position;

        while (timeElapsed < duration)
        {
            transform.position = Vector3.Lerp(fromPosition, toPosition, timeElapsed / duration);
            timeElapsed += Time.deltaTime;
            yield return null;
        }

        transform.position = toPosition;

        if (merging)
        {
            Destroy(gameObject);
        }
    }
}
