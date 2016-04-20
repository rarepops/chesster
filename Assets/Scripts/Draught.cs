using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Draught : MonoBehaviour
{
	public int team;
	public Type type;
	public Light glow;
	public bool canAttack;
	public List<Square> canMove;
	public int line
	{
		get
		{
			if(square == null)
			{
				return -1;
			}
			return square.GetComponent<Square>().line;
		}
	}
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

	private GameObject square;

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
