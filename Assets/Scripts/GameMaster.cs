using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class GameMaster : MonoBehaviour
{
	public static GameMaster GM;
	public BoardGenerator bg;
	public List<GameObject> UI;
	public int gameState;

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
		InvokeRepeating("UpdateTime", 0, 0.1f);
	}

	void Update ()
	{

	}

	void UpdateTime ()
	{
		int seconds = (int) Time.time + 1;
		int minutes = seconds / 60;
		seconds %= 60;
		UI[0].GetComponent<Text>().text = "Time Passed: " + minutes.ToString("00") + ":" + seconds.ToString("00");
	}


}
