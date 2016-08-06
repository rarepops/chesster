using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class GameMaster : MonoBehaviour
{
    public static GameMaster GM;
    public List<GameObject> UI;
    public List<Draught> selectableDraughts;
    public Draught selectedDraught;
    public int gameState;
    public bool finished;
    public WinHandler wh;
    public int round;
    public List<AudioClip> audioClips;

    void Awake ()
    {
        if(GM == null)
        {
            GM = this;
        }
        else
        {
            Destroy(this);
        }
        round = 0;
        InvokeRepeating("UpdateTime", 0, 0.9f);
        Invoke("InitRound", 0.05f);
    }

    public void SelectDraught (Draught draughtSelected)
    {
        bool validSelection = false;
        foreach(Draught draught in selectableDraughts)
        {
            if(draught == draughtSelected)
            {
                validSelection = true;
            }
        }
        if(validSelection)
        {
            if(selectedDraught != null)
            {
                selectedDraught.ToggleGlow(false);
            }

            if(selectedDraught == draughtSelected)
            {
                selectedDraught.ToggleGlow(false);
                selectedDraught = null;
            }
            else
            {
                selectedDraught = draughtSelected;
                selectedDraught.ToggleGlow(true);
            }
        }
    }

    public void ClickedSquare (Square squareClicked)
    {
        if(selectedDraught != null)
        {
            foreach(Square square in selectedDraught.validMovementSquares)
            {
                if(square == squareClicked)
                {
                    selectableDraughts.Clear();
                    selectableDraughts.Add(selectedDraught);
                    if(selectedDraught.state == DraughtState.Attack)
                    {
                        selectedDraught.transform.position = squareClicked.positionCalculatedDraught;
                        selectedDraught.PlaySound(selectedDraught.GetComponent<AudioSource>(), selectedDraught.audioClips[1]);

                        Square enemySquare = BoardGenerator.BG.GetSquare((selectedDraught.row + squareClicked.row) / 2, (selectedDraught.column + squareClicked.column) / 2);
                        Draught toDestroy = enemySquare.draught;
                        enemySquare.ClearSquare();

                        BoardGenerator.BG.draughtList.Remove(toDestroy);
                        DestroyImmediate(toDestroy.gameObject);
                        squareClicked.ToggleGlow(false);

                        BoardGenerator.BG.PopulateDraughtList();
                        selectedDraught.Compute(squareClicked.row, squareClicked.column);
                        if(selectedDraught.state != DraughtState.Attack)
                        {
                            SelectDraught(selectedDraught);
                            NextRound();
                        }
                        SelectDraught(selectedDraught);
                    }
                    else
                    {
                        if(selectedDraught.state == DraughtState.Move)
                        {
                            selectedDraught.ToggleGlow(false);
                            selectedDraught.transform.position = squareClicked.positionCalculatedDraught;
                            selectedDraught.PlaySound(selectedDraught.GetComponent<AudioSource>(), selectedDraught.audioClips[1]);
                            Invoke("NextRound", 0.1f);
                        }
                    }
                }
            }
        }
    }

    void InitRound ()
    {
        UI[1].GetComponent<Text>().text = "Turn: Team " + gameState;
        bool forceAttack = false;
        List<Draught> draughts = BoardGenerator.BG.GetDraughts(gameState);
        List<Draught> attackingDraughts = new List<Draught>();
        List<Draught> movableDraughts = new List<Draught>();
        if (round != 0)
        {
            foreach (Draught draught in BoardGenerator.BG.draughtList)
            {
                draught.Promote();
            }
        }
        else
        {
            PlaySound(Camera.main.GetComponent<AudioSource>(), audioClips[0], false);
        }
        foreach(Draught draught in draughts)
        {
            draught.Compute();
            if(draught.state == DraughtState.Attack)
            {
                forceAttack = true;
                attackingDraughts.Add(draught);
            }
            if(draught.state == DraughtState.Move)
            {
                movableDraughts.Add(draught);
            }
        }

        if(forceAttack)
        {
            selectableDraughts = attackingDraughts;
        }
        else
        {
            selectableDraughts = movableDraughts;
        }
        ++round;
    }

    void NextRound ()
    {
        CheckVictory();
        if(!finished)
        {
            gameState = (gameState) % 2 + 1;
            selectedDraught = null;
            Invoke("InitRound", 0.05f);
        }
    }

    void CheckVictory ()
    {
        if(gameState == 1)
        {
            if(BoardGenerator.BG.GetDraughts(2).Count == 0)
            {
                selectableDraughts.Clear();
                wh.ToggleWin(1);
                finished = true;
                PlaySound(Camera.main.GetComponent<AudioSource>(), audioClips[1],false);
            }
        }
        if(gameState == 2)
        {
            if(BoardGenerator.BG.GetDraughts(1).Count == 0)
            {
                selectableDraughts.Clear();
                wh.ToggleWin(2);
                PlaySound(Camera.main.GetComponent<AudioSource>(), audioClips[1],false);
                finished = true;
            }
        }
        if(finished)
        {
            foreach(Draught draught in BoardGenerator.BG.draughtList)
            {
                draught.ToggleGlow(false);
            }
        }
    }

    void UpdateTime ()
    {
        if(!finished)
        {
            int seconds = (int) Time.timeSinceLevelLoad + 1;
            int minutes = seconds / 60;
            seconds %= 60;
            UI[0].GetComponent<Text>().text = "Time Passed: " + minutes.ToString("00") + ":" + seconds.ToString("00");
        }
    }

    public static void PlaySound(AudioSource audioSrc, AudioClip ac,bool loop)
    {
        audioSrc.clip = ac;
        audioSrc.loop = loop;
        audioSrc.Play();
    }
}
