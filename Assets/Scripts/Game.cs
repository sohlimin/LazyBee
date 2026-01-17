using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// The public class needs to have the same name as the empty it is assigned to	
public class Game : MonoBehaviour
{
	public Tile[,] grid = new Tile[16, 16];
	public List<Tile> tilesToCheck = new List<Tile>();

	public bool canInteract = true;
	public int availClicks = 3;
	public int totalMines;

	private int minesCleared = 0;
	private int timesClicked = 0;
	private int blankCleared;

	// Start is called before the first frame update
	void Start()
	{
		// Place Wanted Number of Mines
		for (int i = 0; i < totalMines; i++)
		{
			PlaceMines();
		}

		PlaceClues();
		PlaceBlanks();
	}

	// Update is called once per frame
	void Update()
	{
		if (availClicks == 0)
			SetInteraction(false);

		CheckInput();
	}

	public void SetInteraction(bool interact)
	{
		canInteract = interact;
	}

	private void CheckInput()
	{
		// Uncovers tile when clicked
		if (Input.GetButtonDown("Fire1"))
		{
			Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);

			int x = Mathf.RoundToInt(mousePosition.x);
			int y = Mathf.RoundToInt(mousePosition.y);
			
			// Ignoring clicks outside of the game board (UI.)
			if (x < 16 && y < 16 && x > 0 && y > 0 && canInteract)
			{
				// this code subtracts one available click everytime the player clicks
				availClicks--;

				if (availClicks < 1)
				{
					//availClicks--;
					//-STICK ENDSCREEN CODE HERE RIGHT NOW THIS IS RESTART CODE-//
					//SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
				}
				else if (availClicks > 0)
				{
					// avoiding out of bounds
					if (x > 16 || y > 16 || x < 0 || y < 0)
						return;

					Tile tile = grid[x, y];

					//- this is for flags
					if (tile.tileState == Tile.TileState.Normal)
					{
						if (tile.isCovered)
						{
							if (tile.wasClicked == false)
							{
								timesClicked++;
								if (timesClicked % 2 == 0 && tile.tileKind != Tile.TileKind.Blank)
								{
									UncoverRandomTile();
								}
								//This stupidity is here due to an edge case I couldn't solve otherwise. I'm sorry. 
								else if (timesClicked % 2 == 0 && tile.tileKind == Tile.TileKind.Blank)
								{
									if (blankCleared == 0)
									{
										blankCleared++;
									}
									UncoverRandomTile();
								}
							}
							// Checking if Mine is Clicked and the Tile wasn't already clicked
							if (tile.tileKind == Tile.TileKind.Mine && tile.wasClicked == false)
							{
								tile.SetClickedMine();
								minesCleared++;
								availClicks += 2;
							}
							else
							{
								tile.SetIsCovered(false);
							}

							if (tile.tileKind == Tile.TileKind.Blank)
							{
								RevealAdjacentTilesForTileAt(x, y);
							}
						}
					}
				}
			}
		}
	}

	public int GetTotalMines()
	{
		return totalMines;
	}

	public int GetMinesCleared()
	{
		return minesCleared;
	}

	public int GetTimesClicked()
	{
		return timesClicked;
	}

	public int GetAvailClicks()
    {
		return availClicks;
    }

	void PlaceMines()
	{
		// min (0) is inclusive, and max (9) is exclusive, so this actually produces a range of 0-8
		// this code gives two random numbers for x and y (grid positions)
		int x = UnityEngine.Random.Range(0, 16);
		int y = UnityEngine.Random.Range(0, 16);

		// calling index of array at x,y to check if there's anything there. 
		// If there isn't, we put something there
		if (grid[x, y] == null)
		{
			Tile mineTile = Instantiate(Resources.Load("Prefabs/mine", typeof(Tile)), new Vector3(x, y, 0), Quaternion.identity) as Tile;

			grid[x, y] = mineTile;
			// Debugging with concatenation to show where mines were placed
			//Debug.Log("(" + x + ", " + y + ")");

		}
		else
		{
			PlaceMines();
		}
	}

	void UncoverRandomTile()
	{
		bool uncoveredTile = false;
		int tries = 0;
		//Debug.Log("Tile @  is a working");
		while (uncoveredTile == false)
		{
			tries++;

			// Random Coordinates
			int x = UnityEngine.Random.Range(0, 16);
			int y = UnityEngine.Random.Range(0, 16);

			// If there's something there
			if (grid[x, y] != null)
			{
				Tile tile = grid[x, y];

				// If the Tile is there...
				if (blankCleared != 0)
				{
					if (tile.tileKind == Tile.TileKind.Clue && tile.isCovered == true)
					{
						Debug.Log("Tile @ (" + x + ", " + y + ") was revealed");
						//...Uncover it!
						tile.SetIsCovered(false);
						uncoveredTile = true;
						//RevealAdjacentTilesForTileAt(x, y);
					}
				}
				else if (blankCleared == 0)
                {
					if (tile.tileKind == Tile.TileKind.Blank && tile.isCovered == true)
                    {
						Debug.Log("Tile @ (" + x + ", " + y + ") was revealed");
						//...Uncover it!
						tile.SetIsCovered(false);
						uncoveredTile = true;
						RevealAdjacentTilesForTileAt(x, y);
					}
				}
				
			}

			// getting out of infinite loop theoretically
			if (tries > 999)
				break;
		}
	}

	void PlaceClues()
	{
		for (int y = 0; y < 16; y++)
		{
			for (int x = 0; x < 16; x++)
			{
				if (grid[x, y] == null)
				{
					//- Nothing is here, can't be a mine..
					int numMines = 0;

					//- North
					if (y + 1 < 16)
					{
						if (grid[x, y + 1] != null && grid[x, y + 1].tileKind == Tile.TileKind.Mine)
						{
							numMines++;
						}
					}

					//- East
					if (x + 1 < 16)
					{
						if (grid[x + 1, y] != null && grid[x + 1, y].tileKind == Tile.TileKind.Mine)
						{
							numMines++;
						}
					}

					//- South
					if (y - 1 >= 0)
					{
						if (grid[x, y - 1] != null && grid[x, y - 1].tileKind == Tile.TileKind.Mine)
						{
							numMines++;
						}
					}

					//- West
					if (x - 1 >= 0)
					{
						if (grid[x - 1, y] != null && grid[x - 1, y].tileKind == Tile.TileKind.Mine)
						{
							numMines++;
						}
					}

					//- NE
					if (x + 1 < 16 && y + 1 < 16)
					{
						if (grid[x + 1, y + 1] != null && grid[x + 1, y + 1].tileKind == Tile.TileKind.Mine)
						{
							numMines++;
						}
					}

					//- NW
					if (x - 1 >= 0 && y + 1 < 16)
					{
						if (grid[x - 1, y + 1] != null && grid[x - 1, y + 1].tileKind == Tile.TileKind.Mine)
						{
							numMines++;
						}
					}

					//- SE
					if (x + 1 < 16 && y - 1 >= 0)
					{
						if (grid[x + 1, y - 1] != null && grid[x + 1, y - 1].tileKind == Tile.TileKind.Mine)
						{
							numMines++;
						}
					}

					//- SW
					if (x - 1 >= 0 && y - 1 >= 0)
					{
						if (grid[x - 1, y - 1] != null && grid[x - 1, y - 1].tileKind == Tile.TileKind.Mine)
						{
							numMines++;
						}
					}

					if (numMines > 0)
					{
						Tile clueTile = Instantiate(Resources.Load("Prefabs/" + numMines, typeof(Tile)), new Vector3(x, y, 0), Quaternion.identity) as Tile;

						grid[x, y] = clueTile;
					}
				}
			}
		}
	}

	void PlaceBlanks()
	{
		for (int y = 0; y < 16; y++)
		{
			for (int x = 0; x < 16; x++)
			{

				if (grid[x, y] == null)
				{
					Tile blankTile = Instantiate(Resources.Load("Prefabs/blank", typeof(Tile)), new Vector3(x, y, 0), Quaternion.identity) as Tile;
					grid[x, y] = blankTile;
				}
			}
		}
	}
	
	void RevealAdjacentTilesForTileAt(int x, int y)
	{
		//- This to use the blankCleared variable as a flag to check if any blank tiles have been uncovered, to keep things fair for the player. 
		if (blankCleared == 0)
		{
			blankCleared++;
		}
		//- North as long as within top bounds of grid
		if ((y + 1) < 16)
		{
			CheckTileAt(x, y + 1);
		}

		//- East as long as within right bounds of grid
		if ((x + 1) < 16)
		{
			CheckTileAt(x + 1, y);
		}

		//- South as long as within bottom bounds of grid
		if ((y - 1) >= 0)
		{
			CheckTileAt(x, y - 1);
		}

		//- West as long as within left bounds of grid
		if ((x - 1) >= 0)
		{
			CheckTileAt(x - 1, y);
		}

		//- NE as long as within top and right bounds
		if ((y + 1) < 16 && (x + 1) < 16)
		{
			CheckTileAt(x + 1, y + 1);
		}

		//-NW as long as within top and left bounds
		if ((y + 1 < 16) && (x - 1) >= 0)
		{
			CheckTileAt(x - 1, y + 1);
		}

		//-SE as long as within bottom and right bounds
		if ((y - 1) >= 0 && (x + 1) < 16)
		{
			CheckTileAt(x + 1, y - 1);
		}

		//-SW as long as within bottom and left bounds
		if ((y - 1) >= 0 && (x - 1) >= 0)
		{
			CheckTileAt(x - 1, y - 1);

		}

		for (int i = tilesToCheck.Count - 1; i >= 0; i--)
        {
			if(tilesToCheck[i].didCheck)
            {
				tilesToCheck.RemoveAt(i);
            }
        }

		if(tilesToCheck.Count > 0)
        {
			RevealAdjacentTilesForTiles();
        }
	}

	private void RevealAdjacentTilesForTiles ()
	//THIS CODE BLOCK DID NOT CAUSE A MEMORY LEAK ON ITS OWN
    {
		for (int i = 0; i < tilesToCheck.Count; i++)
        {
			Tile tile = tilesToCheck[i];
			int x = (int)tile.gameObject.transform.localPosition.x;
			int y = (int)tile.gameObject.transform.localPosition.y;
			tile.didCheck = true;
			//-only set if there is no flag on it
			if (tile.tileState != Tile.TileState.Flagged)
			{
				tile.SetIsCovered(false);
			}
			//- We know all the tilesToCheck list tiles are all blanks so we don't have to check
			//- if the tile is a blank tile before calling RevealAdjacentTilesForTileAt(x,y)
			RevealAdjacentTilesForTileAt(x, y);
        }
    }

	private void CheckTileAt(int x, int y)
	{
		Tile tile = grid[x, y];

		if (tile.tileKind == Tile.TileKind.Blank)
		{
			tilesToCheck.Add(tile);
			//Debug.Log("Tile @ (" + x + ", " + y + ") is a Blank Tile");
		}
		else if (tile.tileKind == Tile.TileKind.Clue)
		{
			tile.SetIsCovered(false);
			//Debug.Log("Tile @ (" + x + ", " + y + ") is a Clue Tile");

		}
		else if (tile.tileKind == Tile.TileKind.Mine)
		{
			//Debug.Log("Tile @ (" + x + ", " + y + ") is a Mine Tile");

		}
	}
}
