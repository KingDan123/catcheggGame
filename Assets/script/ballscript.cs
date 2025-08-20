using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ballscript : MonoBehaviour {
	
	void Update () {
		float fallSpeed = 2 * Time.deltaTime;
		transform.position -= new Vector3(0, fallSpeed, 0);
		if (transform.position.y < -1 || transform.position.y >=100)
		{
			//Destroy this gameobject (and all attached components)
			Destroy(gameObject);
		}
	}
	
	
}
