using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class playermove : MonoBehaviour {
	public int theScore;

	public int speed = 8;

	void Update () {
		//These two lines are all there is to the actual movement..
		float moveInput = Input.GetAxis("Horizontal") * Time.deltaTime * speed;
		transform.position += new Vector3(moveInput, 0, 0);
		//Restrict movement between two values 
		if (transform.position.x <= -14.9f || transform.position.x >= 11f)
		{
			float xPos = Mathf.Clamp(transform.position.x, -14.9f, 11f);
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
