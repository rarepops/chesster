using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Draught : MonoBehaviour
{
    public int team;
    public DraughtType type;
    public Light glow;
    public DraughtState state;
    public List<Square> validMovementSquares;
    public List<AudioClip> audioClips;

    public int row;
    public int column;

    private AudioSource _audioSrc;

    void Awake()
    {
        _audioSrc = GetComponent<AudioSource>();
    }

    public void Promote ()
    {
        if(type != DraughtType.King)
        {
            if(team == 1)
            {
                if(row == BoardGenerator.BG.squaresNumber - 1)
                {
                    transform.GetChild(0).gameObject.SetActive(true);
                    type = DraughtType.King;
                }
            }
            if(team == 2)
            {
                if(row == 0)
                {
                    transform.GetChild(0).gameObject.SetActive(true);
                    type = DraughtType.King;
                }
            }
        }
    }

    public void Compute ()
    {
        List<Square> tmpValidMovementSquares = new List<Square>();
        if(team == 1 || type == DraughtType.King)
        {
            if(IsInsideBounds(row + 1))
            {
                if(IsInsideBounds(column - 1))
                {
                    tmpValidMovementSquares.Add(BoardGenerator.BG.GetSquare(row + 1, column - 1));
                }
                if(IsInsideBounds(column + 1))
                {
                    tmpValidMovementSquares.Add(BoardGenerator.BG.GetSquare(row + 1, column + 1));
                }
            }
        }
        if(team == 2 || type == DraughtType.King)
        {
            if(IsInsideBounds(row - 1))
            {
                if(IsInsideBounds(column - 1))
                {
                    tmpValidMovementSquares.Add(BoardGenerator.BG.GetSquare(row - 1, column - 1));
                }
                if(IsInsideBounds(column + 1))
                {
                    tmpValidMovementSquares.Add(BoardGenerator.BG.GetSquare(row - 1, column + 1));
                }
            }
        }

        List<Square> tmpValidEnemySquares = new List<Square>();
        foreach(Square square in tmpValidMovementSquares)
        {
            if(square.isOccupied)
            {
                if(square.draught.team != team)
                {
                    int tmpRow = square.row + (square.row - row);
                    int tmpColumn = square.column + (square.column - column);
                    if(IsInsideBounds(tmpRow) && IsInsideBounds(tmpColumn))
                    {
                        Square tmpSquare = BoardGenerator.BG.GetSquare(tmpRow, tmpColumn);
                        if(!tmpSquare.isOccupied)
                        {
                            tmpValidEnemySquares.Add(tmpSquare);
                        }
                    }
                }
            }
        }

        if(tmpValidEnemySquares.Count == 0 && tmpValidMovementSquares.Count == 0)
        {
            state = DraughtState.Idle;
            return;
        }
        if(tmpValidEnemySquares.Count != 0)
        {
            validMovementSquares = tmpValidEnemySquares;
            state = DraughtState.Attack;
        }
        else
        {
            for(int i = tmpValidMovementSquares.Count - 1; i >= 0; i--)
            {
                if(tmpValidMovementSquares[i].isOccupied)
                {
                    tmpValidMovementSquares.RemoveAt(i);
                }
            }
            if(tmpValidMovementSquares.Count == 0)
            {
                state = DraughtState.Idle;
                return;
            }
            validMovementSquares = tmpValidMovementSquares;
            state = DraughtState.Move;
        }
    }

    public void Compute (int row, int column)
    {
        List<Square> tmpValidMovementSquares = new List<Square>();
        if(team == 1 || type == DraughtType.King)
        {
            if(IsInsideBounds(row + 1))
            {
                if(IsInsideBounds(column - 1))
                {
                    tmpValidMovementSquares.Add(BoardGenerator.BG.GetSquare(row + 1, column - 1));
                }
                if(IsInsideBounds(column + 1))
                {
                    tmpValidMovementSquares.Add(BoardGenerator.BG.GetSquare(row + 1, column + 1));
                }
            }
        }
        if(team == 2 || type == DraughtType.King)
        {
            if(IsInsideBounds(row - 1))
            {
                if(IsInsideBounds(column - 1))
                {
                    tmpValidMovementSquares.Add(BoardGenerator.BG.GetSquare(row - 1, column - 1));
                }
                if(IsInsideBounds(column + 1))
                {
                    tmpValidMovementSquares.Add(BoardGenerator.BG.GetSquare(row - 1, column + 1));
                }
            }
        }

        List<Square> tmpValidEnemySquares = new List<Square>();
        foreach(Square square in tmpValidMovementSquares)
        {
            if(square.isOccupied)
            {
                if(square.draught.team != team)
                {
                    int tmpRow = square.row + (square.row - row);
                    int tmpColumn = square.column + (square.column - column);
                    if(IsInsideBounds(tmpRow) && IsInsideBounds(tmpColumn))
                    {
                        Square tmpSquare = BoardGenerator.BG.GetSquare(tmpRow, tmpColumn);
                        if(!tmpSquare.isOccupied)
                        {
                            tmpValidEnemySquares.Add(tmpSquare);
                        }
                    }
                }
            }
        }

        if(tmpValidEnemySquares.Count == 0 && tmpValidMovementSquares.Count == 0)
        {
            state = DraughtState.Idle;
            return;
        }
        if(tmpValidEnemySquares.Count != 0)
        {
            validMovementSquares = tmpValidEnemySquares;
            state = DraughtState.Attack;
        }
        else
        {
            for(int i = tmpValidMovementSquares.Count - 1; i >= 0; i--)
            {
                if(tmpValidMovementSquares[i].isOccupied)
                {
                    tmpValidMovementSquares.RemoveAt(i);
                }
            }
            if(tmpValidMovementSquares.Count == 0)
            {
                state = DraughtState.Idle;
                return;
            }
            validMovementSquares = tmpValidMovementSquares;
            state = DraughtState.Move;
        }
    }

    public bool IsInsideBounds (int x)
    {
        if(x >= 0 && x < BoardGenerator.BG.squaresNumber)
        {
            return true;
        }

        return false;
    }

    public void ToggleGlow (bool state)
    {
        foreach(Square square in validMovementSquares)
        {
            square.ToggleGlow(state);
        }
        glow.enabled = state;
    }

    void OnMouseOver ()
    {
        if(Input.GetMouseButtonDown(0))
        {
            Compute();
            GameMaster.GM.SelectDraught(this);
            if (GameMaster.GM.selectedDraught == this)
            {
                PlaySound(_audioSrc, audioClips[0]);
            }
        }
    }

    public void PlaySound(AudioSource audioSrc, AudioClip ac)
    {
        audioSrc.clip = ac;
        audioSrc.Play();
    }
}
