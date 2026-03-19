using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using KModkit;

public class FlagChangeScript : MonoBehaviour {

	[SerializeField] Sprite[] flags;
	public Sprite specialFlag;
	private Sprite newSprite;
	
	public void flagChange(){
	newSprite = flags[UnityEngine.Random.Range(0, flags.Length)];
	gameObject.GetComponent<SpriteRenderer>().sprite = newSprite;
	}
	public void flagChangeSpecial(){
		newSprite = specialFlag;
		gameObject.GetComponent<SpriteRenderer>().sprite = specialFlag;
	}
}
	

