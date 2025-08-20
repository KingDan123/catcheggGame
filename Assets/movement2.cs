using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class movement2 : MonoBehaviour {
	public int theScore = 0;
	public int speed = 8;
	void Update () {
		//These two lines are all there is to the actual movement..
		float moveInput = Input.GetAxis("Horizontal") * Time.deltaTime * speed;
		transform.position += new Vector3(moveInput, 0, 0);
		//Restrict movement between two values
		if (transform.position.x <= -8.1f || transform.position.x >= 5.5f)
		{
			float xPos = Mathf.Clamp(transform.position.x, -8.1f, 5.5f);
			//Clamp between min pos & max pos
			transform.position = new Vector3(xPos, transform.position.y, transform.position.z);
		}
	}
	void OnGUI()
	{
		// the game GUI from the playerscript
		GUI.Box (new Rect (0, 0,75,40),"score:" + theScore);
	} 

}
