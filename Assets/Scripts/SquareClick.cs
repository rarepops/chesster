using UnityEngine;
using System.Collections;

public class SquareClick : MonoBehaviour
{
	public Square parentSquare;

	void OnMouseOver ()
	{
		if(Input.GetMouseButtonDown(0))
		{
			//GameMaster.GM.ClickedSquare(parentSquare);
		}
	}
}
