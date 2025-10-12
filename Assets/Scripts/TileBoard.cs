using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TileBoard : MonoBehaviour
{
    public GameManager gameManager;
    public Tile tilePrefab;
    public TileState[] tileStates;

    private TileGrid grid;
    private List<Tile> tiles;  // list of tiles created on board
    private bool waiting;  // waiting for animation to finish
    private bool win;

    private void Awake()
    {
        grid = GetComponentInChildren<TileGrid>();
        tiles = new List<Tile>(16);  // 4x4 grid
    }

    // Clear existing tiles
    public void ClearBoard()
    {
        win = false;
        foreach (var cell in grid.cells)
        {
            cell.tile = null;
        }

        foreach (var tile in tiles)
        {
            Destroy(tile.gameObject);
        }

        tiles.Clear();
    }

    // Make new tile
    public void CreateTile()
    {
        Tile tile = Instantiate(tilePrefab, grid.transform);

        // Set state
        tile.SetState(tileStates[0], 2);
        tile.CreateTile(grid.GetRandomEmptyCell());
        tiles.Add(tile);
    }

    private void Update()
    {
        // User can't move if already moving
        if (!waiting)
        {
            // Get user input

            if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
            {
                // Move up
                MoveTiles(Vector2Int.up, 0, 1, 1, 1);
            }
            else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
            {
                // Move down
                MoveTiles(Vector2Int.down, 0, 1, grid.height - 2, -1);
            }
            else if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
            {
                // Move left
                MoveTiles(Vector2Int.left, 1, 1, 0, 1);
            }
            else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
            {
                // Move right
                MoveTiles(Vector2Int.right, grid.width - 2, -1, 0, 1);
            }
        }
    }

    private void MoveTiles(Vector2Int direction, int startX, int increaseX, int startY, int increaseY)
    {
        bool gameStateChanged = false;

        // If starting on one side fo from that side to the other
        for (int x = startX; x >= 0 && x < grid.width; x += increaseX)
        {
            for (int y = startY; y >= 0 && y < grid.height; y += increaseY)
            {
                TileCell cell = grid.GetCell(x, y);

                if (cell.occupied)
                {
                    // If one tile moves but another doesn't the game state will still change
                    gameStateChanged |= MoveTile(cell.tile, direction);
                }
            }
        }

        if (gameStateChanged)
        {
            // Player can't move until tiles finished moving
            StartCoroutine(WaitForChanges());
        }
    }

    // Returns whether or not a tile was moved
    private bool MoveTile(Tile tile, Vector2Int direction)
    {
        TileCell newCell = null;
        TileCell adjacent = grid.GetAdjacentCell(tile.cell, direction);

        // As long as adjacent cell isn't null can move to it
        while (adjacent != null)
        {
            // Check if tile already there
            if (adjacent.occupied)
            {
                // Merge if possible
                if (CanMerge(tile, adjacent.tile))
                {
                    Merge(tile, adjacent.tile);

                    return true;  // state change
                }

                break;
            }

            newCell = adjacent;
            adjacent = grid.GetAdjacentCell(adjacent, direction);
        }

        if (newCell != null)
        {
            // Move tile
            tile.MoveTo(newCell);
            return true;
        }

        return false;
    }

    // Check if tile can move
    private bool CanMerge(Tile a, Tile b)
    {
        // Tiles with the same number can be merged
        return a.number == b.number && !b.locked;
    }

    private void Merge(Tile a, Tile b)
    {
        tiles.Remove(a);
        a.Merge(b.cell);

        // Update states & number
        int index = Mathf.Clamp(IndexOf(b.state) + 1, 0, tileStates.Length - 1);
        int number = b.number * 2;  // when 2 tiles merged their values added together
        b.SetState(tileStates[index], number);

        gameManager.IncreaseScore(number);  // increase score by new number
    }

    // Help get current state
    private int IndexOf(TileState state)
    {
        for (int i = 0; i < tileStates.Length; i++)
        {
            if (state == tileStates[i])
            {
                return i;
            }
        }

        return -1;  // if no state found
    }

    // Player must wait for changes before can move again
    private IEnumerator WaitForChanges()
    {
        waiting = true;

        yield return new WaitForSeconds(0.1f);

        waiting = false;

        // Unlock tiles
        foreach (var tile in tiles)
        {
            tile.locked = false;
        }

        // Make new tile
        if (tiles.Count != grid.size)
        {
            CreateTile();
        }

        // Check if player lost
        if (CheckForGameOver())
        {
            if (win)
            {
                // Pull up gamewin screen
                gameManager.GameWin();
            }
            else
            {
                // Pull up gameover screen
                gameManager.GameOver();
            }
        }
    }

    // Game Over = full board and can't merger
    private bool CheckForGameOver()
    {
        // Check to see if player won
        foreach (var tile in tiles)
        {
            if (tile.number == gameManager.gameState)
            {
                win = true;
                return true;
            }
        }

        // Board not full
        if (tiles.Count != grid.size)
        {
            return false;
        }

        // If tiles can merge
        foreach (var tile in tiles)
        {
            TileCell upTile = grid.GetAdjacentCell(tile.cell, Vector2Int.up);
            TileCell downTile = grid.GetAdjacentCell(tile.cell, Vector2Int.down);
            TileCell leftTile = grid.GetAdjacentCell(tile.cell, Vector2Int.left);
            TileCell rightTile = grid.GetAdjacentCell(tile.cell, Vector2Int.right);

            if (upTile != null && CanMerge(tile, upTile.tile)) return false;
            if (downTile != null && CanMerge(tile, downTile.tile)) return false;
            if (leftTile != null && CanMerge(tile, leftTile.tile)) return false;
            if (rightTile != null && CanMerge(tile, leftTile.tile)) return false;
        }

        return true;
    }

}
