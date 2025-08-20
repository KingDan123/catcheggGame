using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ballcollider2 : MonoBehaviour {
	public int score = 0;
    public Text highscore;
	movement2 myPlayerScript;
    void start() {
        highscore.text = PlayerPrefs.GetInt("Highscore",0).ToString();
    }
	//Automatically run when a scene starts
	void Awake()
	{
		myPlayerScript = GetComponent<movement2>();

	}

	//Triggered by Unity's Physics
	void OnTriggerEnter(Collider other)
	{
		//In this game we don't need to check *what* we hit; it must be the eggs
		GameObject collisionGO = other.gameObject;
		Destroy(collisionGO);
		Debug.Log ("collide");
		score++;
		myPlayerScript.theScore=score;
        PlayerPrefs.SetInt("Highscore",score);
		if(score==20){
			Debug.Log ("completed");
		}

	}
}
