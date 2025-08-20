using UnityEngine;
using System.Collections;

public class SpawnerScript : MonoBehaviour {

    public Transform ball;
//	public 		int i=0;
	public float time = 10f;
	void Start(){
	InvokeRepeating ("SpawnEgg", 1, 2);

	}
	void Destroy(){
		Destroy (gameObject);
	
	}		
    void SpawnEgg()
	{
			float addXPos = Random.Range (-13f,10f);
	 
		Vector3 spawnPos = transform.position + new Vector3 (addXPos, 7, 0);
		Instantiate (ball, spawnPos, Quaternion.identity);

		if (spawnPos.x <= -14.8f || spawnPos.x >= 11f) {
			gameObject.SetActive (false);
			time /= 2f;
			transform.position=new Vector3(Random.Range (-13f,10f),25f,-8.5f); 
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

