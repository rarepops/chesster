using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class BoardGenerator : MonoBehaviour
{
    public static BoardGenerator BG;
	public GameObject squareLight;
	public GameObject squareDark;
	public GameObject checkerLight;
	public GameObject checkerDark;
	public Mesh checkerMesh;
	public List<Draught> checkers = new List<Draught>();

	public float scale;
	public float distanceScale;
	public float distance
	{
		get
		{
			return scale * distanceScale;
		}
	}
	public bool regenerate = true;
	[Range(1, 16)]
	public int squaresNumber;
	[Range(1, 8)]
	public int checkerRows;

	public int calculatedCheckerRows
	{
		get
		{
			if(checkerRows >= squaresNumber / 2)
			{
				return squaresNumber / 2 - (squaresNumber % 2 == 0 ? 1 : 0);
			}
			return checkerRows;
		}
	}

	public bool flipped;
	public bool debugDraw;

	private GameObject[][] squares;
	private char[] letter = { 'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i', 'j', 'k', 'l', 'm', 'n', 'o', 'p' };


	void Awake ()
	{
        if(BG == null)
        {
            BG = this;
        }
        else
        {
            Destroy(this);
        }
    }

	void Update ()
	{
		if(regenerate)
		{
			regenerate = false;
			DeleteChildren();
			GenerateChildren();
			GenerateSquares();
			GenerateCheckers(checkerLight, 0, 1);
			GenerateCheckers(checkerDark, squaresNumber - calculatedCheckerRows, 2);
		}
	}
	public Square GetSquare (int line, int row)
	{
		return squares[line][row].GetComponent<Square>();
	}

	void GenerateSquares ()
	{
		squares = new GameObject[squaresNumber][];
		GameObject tmpSquare;
		Vector3 normalizationVector = new Vector3(scale, 0, scale) - new Vector3(squaresNumber / 2 * scale + squaresNumber / 2 * distanceScale, 0, squaresNumber / 2 * scale + squaresNumber / 2 * distanceScale);
		for(int i = 0; i < squaresNumber; i++)
		{
			squares[i] = new GameObject[squaresNumber];
			for(int j = 0; j < squaresNumber; j++)
			{
				if((i + j) % 2 == 0)
				{
					tmpSquare = (GameObject) Instantiate(squareLight, new Vector3(i * scale + i * distance, 0, j * scale + j * distance) + normalizationVector + transform.position, Quaternion.identity);
				}
				else
				{
					tmpSquare = (GameObject) Instantiate(squareDark, new Vector3(i * scale + i * distance, 0, j * scale + j * distance) + normalizationVector + transform.position, Quaternion.identity);
				}
				tmpSquare.name = "Square " + letter[i] + "-" + (j + 1);
				tmpSquare.transform.SetParent(transform.GetChild(0));
				tmpSquare.transform.localScale = new Vector3(scale, scale / 2, scale);
				tmpSquare.GetComponent<Square>().row = i;
				tmpSquare.GetComponent<Square>().column = j;
				squares[i][j] = tmpSquare;
			}
		}
	}

	void GenerateCheckers (GameObject checker, int startingRow, int team)
	{
		int flip = 0;
		if(flipped)
		{
			flip = 1;
		}

		int x = 1;
		for(int i = startingRow; i < startingRow + calculatedCheckerRows; i++)
		{
			for(int j = flip + (i % 2) * (flipped ? -1 : 1); j < squaresNumber; j += 2)
			{
				GameObject tmpD = (GameObject) Instantiate(checker, squares[i][j].GetComponent<Square>().positionCalculatedDraught, transform.rotation);
				tmpD.name = tmpD.name.Replace("(Clone)", "") + " " + (x++);
				tmpD.transform.localScale = new Vector3(scale, scale, scale);
				tmpD.transform.SetParent(transform.GetChild(1));
				tmpD.GetComponent<Draught>().team = team;
				checkers.Add(tmpD.GetComponent<Draught>());
			}
		}
	}

	void DeleteChildren ()
	{
		for(int i = transform.childCount - 1; i >= 0; i--)
		{
			DestroyImmediate(transform.GetChild(i).gameObject);
		}
	}

	void GenerateChildren ()
	{
		GameObject tmp = new GameObject("Squares");
		tmp.transform.SetParent(transform);
		tmp = new GameObject("Checkers");
		tmp.transform.SetParent(transform);
	}

	void OnDrawGizmos ()
	{
		if(debugDraw)
		{
			Vector3 normalizationVector = new Vector3(scale, 0, scale) - new Vector3(squaresNumber / 2 * scale + squaresNumber / 2 * distanceScale, 0, squaresNumber / 2 * scale + squaresNumber / 2 * distanceScale);
			for(int i = 0; i < squaresNumber; i++)
			{
				for(int j = 0; j < squaresNumber; j++)
				{
					if((i + j) % 2 == 0)
					{
						Gizmos.color = Color.white;
					}
					else
					{
						Gizmos.color = Color.black;
					}
					Gizmos.DrawWireCube(new Vector3(i * scale + i * distance, 0, j * scale + j * distance) + normalizationVector + transform.position, new Vector3(scale * 2, scale, scale * 2));
				}
			}

			int flip = 0;
			if(flipped)
			{
				flip = 1;
			}

			Gizmos.color = Color.white;
			for(int i = 0; i < calculatedCheckerRows; i++)
			{
				for(int j = flip + (i % 2) * (flipped ? -1 : 1); j < squaresNumber; j += 2)
				{
					Gizmos.DrawWireMesh(checkerMesh, new Vector3(i * scale + i * distance, squareLight.GetComponent<Square>().height * scale, j * scale + j * distance) + normalizationVector + transform.position, Quaternion.identity, new Vector3(scale, scale, scale));
				}
			}

			Gizmos.color = Color.black;
			for(int i = squaresNumber - calculatedCheckerRows; i < squaresNumber; i++)
			{
				for(int j = flip + (i % 2) * (flipped ? -1 : 1); j < squaresNumber; j += 2)
				{
					Gizmos.DrawWireMesh(checkerMesh, new Vector3(i * scale + i * distance, squareDark.GetComponent<Square>().height * scale, j * scale + j * distance) + normalizationVector + transform.position, Quaternion.identity, new Vector3(scale, scale, scale));
				}
			}
		}
	}
}
