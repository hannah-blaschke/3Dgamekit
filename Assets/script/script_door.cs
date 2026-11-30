using UnityEngine;
using System.Collections;

public class script_door : MonoBehaviour {

	public string tagPlayer =  "Player";

	public float angulo = 45f;

	private bool abrir = false;

	// Use this for initialization
	void Start () {
	
	}
	
	// Update is called once per frame
	void Update () {
	
	}


	void OnTriggerStay(Collider other) {

		if(other.tag == "Player"){

			if(Input.GetKey(KeyCode.E))
			{

				if (abrir) {
					fecharPorta ();
					//abrir = false;
				} else {
					abrirPorta ();
					//abrir = true;
				}

			}
		}

	}


	public void abrirPorta(){
	
		Quaternion rotPorta = this.transform.rotation;

		do{
			this.transform.Rotate (Vector3.up * Time.deltaTime * angulo, Space.World);
		}while(rotPorta.y < 0.4f);

		/*if (rotPorta.y < 0.43f) {
			this.transform.Rotate (Vector3.up * Time.deltaTime * angulo, Space.World);
		} 
		if (rotPorta.y > 0.4f) {
			abrir = true;
		}*/


	}
	public void fecharPorta(){

		Quaternion rotPorta = this.transform.rotation;

		if (rotPorta.y > 0.4f) {
			this.transform.Rotate (Vector3.up * Time.deltaTime * angulo * -1, Space.World);
		}
		print (rotPorta.y);
		if (rotPorta.y >= 0.0) {
			abrir = false;
		}




	}
}
