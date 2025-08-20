using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class spawnerscript2 : MonoBehaviour {

	public Transform ball2;
	//	public 		int i=0;
	public float time = 1f;
	void Start(){
		InvokeRepeating ("SpawnEgg", 1, 2);

	}
	void Destroy(){
		Destroy (gameObject);

	}		
	void SpawnEgg()
	{
		float addXPos = Random.Range (-8f,4f);

		Vector3 spawnPos = transform.position + new Vector3 (addXPos, 7, 0);
		Instantiate (ball2, spawnPos, Quaternion.identity);

		if (spawnPos.x <= -8f || spawnPos.x >= 5.4f)
		{
			gameObject.SetActive (false);
			time /= 2f;
			transform.position=new Vector3(Random.Range (-7f,4f),25f,-8.5f);
			gameObject.SetActive (true);
			//Destroy (gameObject);
			Debug.Log ("destroy");
		}
		else {

			gameObject.SetActive (true);

			Debug.Log("gameon");
		}
	}
}
