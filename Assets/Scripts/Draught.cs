using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Draught : MonoBehaviour
{
    public int team;
    public Type type;
    public Light glow;
    public bool canAttack;
    public List<Square> validMovementSquares;


    public int row
    {
        get
        {
            if(square == null)
            {
                return -1;
            }
            return square.GetComponent<Square>().row;
        }
    }

    public int column
    {
        get
        {
            if(square == null)
            {
                return -1;
            }
            return square.GetComponent<Square>().column;
        }
    }

    private GameObject square;

    private void Compute ()
    {
        List<Square> tmpValidSquares = new List<Square>();
        if(team == 1 || type == Type.King)
        {
            if(IsInsideBounds(row - 1) && IsInsideBounds(column - 1))
            {

            }
        }
    }

    public bool IsInsideBounds (int x)
{
    if(x > 0 && x < BoardGenerator.BG.squaresNumber)
    {
        return true;
    }

    return false;
}

public void ToggleGlow (bool state)
{
    glow.enabled = state;
}

void OnMouseOver ()
{
    if(Input.GetMouseButtonDown(0))
    {

    }
}

void OnTriggerEnter (Collider col)
{
    if(col != null)
    {
        square = col.gameObject;
    }
}
}
