using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tile : MonoBehaviour
{
    public enum TileKind
    {
        Blank,
        Mine,
        Clue
    }

    public enum TileState
    {
        Normal,
        Flagged
    }

    public bool isCovered = true;
    public bool didCheck = false;

    public bool wasClicked = false;

    public Sprite coveredSprite;
    public Sprite flagSprite;
    public Sprite mineClicked;

    public TileKind tileKind = TileKind.Blank;

    public TileState tileState = TileState.Normal;

    private Sprite defaultSprite;

    private void Start ()
    {
        defaultSprite = GetComponent<SpriteRenderer>().sprite;
        GetComponent<SpriteRenderer>().sprite = coveredSprite;
    }

    public void SetIsCovered (bool covered)
    {
        if (tileKind != TileKind.Mine)
        {
            isCovered = false;
            GetComponent<SpriteRenderer>().sprite = defaultSprite; 
        }
    }

    public void SetClickedMine()
    {
        if (wasClicked != true)
        {
            GetComponent<SpriteRenderer>().sprite = mineClicked;
            wasClicked = true;
        }
    }
}
