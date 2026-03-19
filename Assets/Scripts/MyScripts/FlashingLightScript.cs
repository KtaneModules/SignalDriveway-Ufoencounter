using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using KModkit;

public class FlashingLightScript : MonoBehaviour {

	private static readonly string[] alphabet = new[] {"A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z"};
	public TextMesh DisplayText;

	public void stageResetLights(){
		DisplayText.text = alphabet[UnityEngine.Random.Range(0,alphabet.Length)];
	}
	public void stageLightsClear(){
		DisplayText.text = "";
	}
}
