using UnityEngine;
using System.Collections;

public class Square : MonoBehaviour
{
	public Draught draught;
	public Light glow;
	public int row;
	public int column;

	public float height
	{
		get
		{
			return transform.GetChild(0).localScale.y * transform.localScale.y;
		}
	}

	public Vector3 positionCalculatedDraught
	{
		get
		{
			return new Vector3(transform.position.x, transform.position.y + height, transform.position.z);
		}
	}

	public bool isOccupied;
    

	void Awake ()
	{
		transform.GetChild(1).GetComponent<SquareClick>().parentSquare = this;
	}

	public void ToggleGlow (bool state)
	{
		glow.enabled = state;
	}

    public void ClearSquare()
    {
        draught = null;
        isOccupied = false;
    }

	void OnTriggerEnter (Collider col)
	{
		if(col != null && col.tag != gameObject.tag)
		{
			draught = col.gameObject.GetComponent<Draught>();
            draught.row = row;
            draught.column = column;
			isOccupied = true;
		}
	}

	void OnTriggerExit (Collider col)
	{
		if(col != null && col.tag != gameObject.tag)
		{
			draught = null;
			isOccupied = false;
		}
	}
}
