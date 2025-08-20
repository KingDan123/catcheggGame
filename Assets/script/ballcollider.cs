using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ballcollider : MonoBehaviour {

	public Text highscore;
	public int score;
	playermove myPlayerScript;
	//Automatically run when a scene starts

	void Awake()
	{
		myPlayerScript = GetComponent<playermove>();
		highscore.text = PlayerPrefs.GetInt ("HIGHSCORE",0).ToString();
	
	}

	//Triggered by Unity's Physics
	void OnTriggerEnter(Collider other)
	{
		//In this game we don't need to check *what* we hit; it must be the eggs
		GameObject collisionGO = other.gameObject;
		Destroy(collisionGO);
		Debug.Log ("collide");
		score++;


		if (score > PlayerPrefs.GetInt ("HIGHSCORE", 0)) {
			PlayerPrefs.SetInt ("HIGHSCORE", score);
			highscore.text = score.ToString ();
		}
		myPlayerScript.theScore=score;

//		if(score==20){
//			Application.LoadLevel (2);
//			}

	}
}
