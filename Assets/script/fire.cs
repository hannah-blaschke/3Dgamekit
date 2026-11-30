using UnityEngine;
using System.Collections;

public class fire : MonoBehaviour {

	// Use this for initialization
	void Start () {
	
		ParticleSystem p = GetComponent<ParticleSystem> ();
		p.Simulate (1f);

	}
	
	// Update is called once per frame
	void Update () {
	
	}
}
