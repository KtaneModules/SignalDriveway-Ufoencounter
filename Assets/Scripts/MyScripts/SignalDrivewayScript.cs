using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using KModkit;

public class SignalDrivewayScript : MonoBehaviour {

	//Setup
		public KMAudio Audio;
		public KMBombInfo bomb;
		public KMBombModule module;

		private int stage = 0;
		static int moduleIdCounter = 1;
		int moduleId;
		private bool moduleSolved = false;
		public KMSelectable[] buttons;

		private static readonly string[] alphabet = new[] {"A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z"};
		private List<string> temporaryAlphabet = new List<string> {"A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z"};
		private static readonly string[] greenSigns = new[] {"W16-1", "W3-3", "W1-5", "W13-1", "W11-1"};
		private static readonly string[] yellowSigns = new[] {"W11-3", "W11-2", "W6-2", "W5-3", "W1-10"};
		private static readonly string[] redSigns = new[] {"W2-5", "W8-8", "W8-2", "W1-15", "W12-2"};
		//All Variables relating to changing the flag and knowing what it is.
		public GameObject flagObject; 
		private SpriteRenderer otherRenderer;
		private string spriteName;

		//Outside Script Variables
		public FlagChangeScript flagReference;
		public FlashingLightScript flashesGreen;
		public FlashingLightScript flashesYellow;
		public FlashingLightScript flashesRed;
		public TextMesh redLight;
		public TextMesh yellowLight;
		public TextMesh greenLight;
		public TextMesh buttonTop;
		public TextMesh buttonMiddle;
		public TextMesh buttonBottom;
		public AudioClip[] sounds;
		private int buttonIndex;

		private int letterDomain1;
		private int letterDomain2;
		private int answer;
		private int randomAnswer1;
		private int randomAnswer2;
		
		void Awake(){
			moduleId = moduleIdCounter++;
			foreach (KMSelectable button in buttons) {
			KMSelectable pressedButton = button;
			button.OnInteract += delegate () { buttonPress(pressedButton); return false; };
			}
		}

		void Start(){
			stageReset();
		}

		void buttonPress(KMSelectable button){
			button.AddInteractionPunch();
			Audio.PlayGameSoundAtTransform(KMSoundOverride.SoundEffect.BigButtonPress, transform);
			if (moduleSolved || (button.GetComponentInChildren<TextMesh>().text == "")){
				return;
			}
			if (button.GetComponentInChildren<TextMesh>().text == alphabet[answer]){
				stageEnding();
				Audio.PlaySoundAtTransform("bulbPress", transform);
			}
			else {
				Debug.Log("[Signal Driveway #" + moduleId + "] Incorrect! You were supposed to click " + alphabet[answer] + " but instead you clicked " + button.GetComponentInChildren<TextMesh>().text);
				GetComponent<KMBombModule>().HandleStrike();
				stage = 0;
				stageEnding();
			}
		}

		void stageEnding(){
			flashesRed.stageLightsClear();
			flashesYellow.stageLightsClear();
			flashesGreen.stageLightsClear();
			buttonTop.text = "";
			buttonMiddle.text = "";
			buttonBottom.text = "";
			StartCoroutine(waitPeriod(3.0f));
		}
		IEnumerator waitPeriod(float delay){
			yield return new WaitForSeconds(delay);
			stageReset();
		}

		public static bool isLetterMiddle(char check, char char1, char char2){
			return check > char1 && check < char2;
		}

		void stageReset(){
			stage++;
			if (stage == 6) {
				moduleSolved = true;
				flashesRed.stageLightsClear();
				flashesYellow.stageLightsClear();
				flashesGreen.stageLightsClear();
				buttonTop.text = "";
				buttonMiddle.text = "";
				buttonBottom.text = "";
				flagReference.flagChangeSpecial();
				GetComponent<KMBombModule>().HandlePass();
				Audio.PlaySoundAtTransform("Victory", transform);
			}
			if (moduleSolved){
				return;
			}
			Debug.Log("[Signal Driveway #" + moduleId + "] Stage " + stage);
			flagReference.flagChange();
			flashesRed.stageResetLights();
			flashesGreen.stageResetLights();
			flashesYellow.stageResetLights();
			temporaryAlphabet = new List<string>{"A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z"};

			SpriteRenderer otherRenderer = flagObject.GetComponent<SpriteRenderer>();
			spriteName = otherRenderer.sprite.name;

			if (greenSigns.Contains(spriteName)){
               letterDomain1 = Array.IndexOf(alphabet, yellowLight.text);
               letterDomain2 = Array.IndexOf(alphabet, redLight.text);

               if (Mathf.Abs(letterDomain1 - letterDomain2) == 0){
                   answer = letterDomain1;
				   temporaryAlphabet.RemoveAt(answer);
               }
               else if (Mathf.Abs(letterDomain1 - letterDomain2) == 1){
                   int randomIndex = UnityEngine.Random.Range(1,3);
                   if (randomIndex == 1){
                       answer = letterDomain1;
					   temporaryAlphabet.RemoveAt(letterDomain1);
					   temporaryAlphabet.RemoveAt(letterDomain2);
                   }
                   else {
                       answer = letterDomain2;
					   temporaryAlphabet.RemoveAt(letterDomain1);
					   temporaryAlphabet.RemoveAt(letterDomain2);
                   }
                   }
				else if (letterDomain1 < letterDomain2){
					answer = UnityEngine.Random.Range(letterDomain1 + 1, letterDomain2);
					temporaryAlphabet.RemoveRange(letterDomain1 + 1, letterDomain2 - letterDomain1);
				}
				else if (letterDomain2 < letterDomain1){
					answer = UnityEngine.Random.Range(letterDomain2 + 1, letterDomain1);
					temporaryAlphabet.RemoveRange(letterDomain2 + 1, letterDomain1 - letterDomain2);
				}

				randomAnswer1 = Array.IndexOf(alphabet, temporaryAlphabet[UnityEngine.Random.Range(0,temporaryAlphabet.Count)]);
				randomAnswer2 = Array.IndexOf(alphabet, temporaryAlphabet[UnityEngine.Random.Range(0,temporaryAlphabet.Count)]);

				 buttonIndex = UnityEngine.Random.Range(1, 4);
               if (buttonIndex == 1){
                   buttonTop.text = alphabet[randomAnswer1];
                   buttonIndex = UnityEngine.Random.Range(1, 3);
                   if (buttonIndex == 1){
                   buttonMiddle.text = alphabet[randomAnswer2];
                   buttonBottom.text = alphabet[answer];
                   }
                   else{
                       buttonBottom.text = alphabet[randomAnswer2];
                       buttonMiddle.text = alphabet[answer];
                   }
               }
               else if (buttonIndex == 2){
                   buttonMiddle.text = alphabet[randomAnswer1];
                   buttonIndex = UnityEngine.Random.Range(1, 3);
                   if (buttonIndex == 1){
                   buttonTop.text = alphabet[randomAnswer2];
                   buttonBottom.text = alphabet[answer];
                   }
                   else{
                       buttonBottom.text = alphabet[randomAnswer2];
                       buttonTop.text = alphabet[answer];
                   }
               }
               else {
                   buttonBottom.text = alphabet[randomAnswer1];
                   buttonIndex = UnityEngine.Random.Range(1, 3);
                   if (buttonIndex == 1){
                   buttonTop.text = alphabet[randomAnswer2];
                   buttonMiddle.text = alphabet[answer];
                   }
                   else{
                       buttonMiddle.text = alphabet[randomAnswer2];
                       buttonTop.text = alphabet[answer];
                   }
               }

			}
			else if (yellowSigns.Contains(spriteName)){
				letterDomain1 = Array.IndexOf(alphabet, greenLight.text);
				letterDomain2 = Array.IndexOf(alphabet, redLight.text);
				if (Mathf.Abs(letterDomain1 - letterDomain2) == 0){
                   answer = letterDomain1;
				   temporaryAlphabet.RemoveAt(answer);
               }
               else if (Mathf.Abs(letterDomain1 - letterDomain2) == 1){
                   int randomIndex = UnityEngine.Random.Range(1,3);
                   if (randomIndex == 1){
                       answer = letterDomain1;
					   temporaryAlphabet.RemoveAt(letterDomain1);
					   temporaryAlphabet.RemoveAt(letterDomain2);
                   }
                   else {
                       answer = letterDomain2;
					   temporaryAlphabet.RemoveAt(letterDomain1);
					   temporaryAlphabet.RemoveAt(letterDomain2);
                   }
                   }
				else if (letterDomain1 < letterDomain2){
					answer = UnityEngine.Random.Range(letterDomain1 + 1, letterDomain2);
					temporaryAlphabet.RemoveRange(letterDomain1 + 1, letterDomain2 - letterDomain1);
				}
				else if (letterDomain2 < letterDomain1){
					answer = UnityEngine.Random.Range(letterDomain2 + 1, letterDomain1);
					temporaryAlphabet.RemoveRange(letterDomain2 + 1, letterDomain1 - letterDomain2);
				}

				randomAnswer1 = Array.IndexOf(alphabet, temporaryAlphabet[UnityEngine.Random.Range(0,temporaryAlphabet.Count)]);
				randomAnswer2 = Array.IndexOf(alphabet, temporaryAlphabet[UnityEngine.Random.Range(0,temporaryAlphabet.Count)]);

				 buttonIndex = UnityEngine.Random.Range(1, 4);
               if (buttonIndex == 1){
                   buttonTop.text = alphabet[randomAnswer1];
                   buttonIndex = UnityEngine.Random.Range(1, 3);
                   if (buttonIndex == 1){
                   buttonMiddle.text = alphabet[randomAnswer2];
                   buttonBottom.text = alphabet[answer];
                   }
                   else{
                       buttonBottom.text = alphabet[randomAnswer2];
                       buttonMiddle.text = alphabet[answer];
                   }
               }
               else if (buttonIndex == 2){
                   buttonMiddle.text = alphabet[randomAnswer1];
                   buttonIndex = UnityEngine.Random.Range(1, 3);
                   if (buttonIndex == 1){
                   buttonTop.text = alphabet[randomAnswer2];
                   buttonBottom.text = alphabet[answer];
                   }
                   else{
                       buttonBottom.text = alphabet[randomAnswer2];
                       buttonTop.text = alphabet[answer];
                   }
               }
               else {
                   buttonBottom.text = alphabet[randomAnswer1];
                   buttonIndex = UnityEngine.Random.Range(1, 3);
                   if (buttonIndex == 1){
                   buttonTop.text = alphabet[randomAnswer2];
                   buttonMiddle.text = alphabet[answer];
                   }
                   else{
                       buttonMiddle.text = alphabet[randomAnswer2];
                       buttonTop.text = alphabet[answer];
                   }
               }
			} 
			else if (redSigns.Contains(spriteName)){
				letterDomain1 = Array.IndexOf(alphabet, greenLight.text);
				letterDomain2 = Array.IndexOf(alphabet, yellowLight.text);
				if (Mathf.Abs(letterDomain1 - letterDomain2) == 0){
                   answer = letterDomain1;
				   temporaryAlphabet.RemoveAt(answer);
               }
               else if (Mathf.Abs(letterDomain1 - letterDomain2) == 1){
                   int randomIndex = UnityEngine.Random.Range(1,3);
                   if (randomIndex == 1){
                       answer = letterDomain1;
					   temporaryAlphabet.RemoveAt(letterDomain1);
					   temporaryAlphabet.RemoveAt(letterDomain2);
                   }
                   else {
                       answer = letterDomain2;
					   temporaryAlphabet.RemoveAt(letterDomain1);
					   temporaryAlphabet.RemoveAt(letterDomain2);
                   }
                   }
				else if (letterDomain1 < letterDomain2){
					answer = UnityEngine.Random.Range(letterDomain1 + 1, letterDomain2);
					temporaryAlphabet.RemoveRange(letterDomain1 + 1, letterDomain2 - letterDomain1);
				}
				else if (letterDomain2 < letterDomain1){
					answer = UnityEngine.Random.Range(letterDomain2 + 1, letterDomain1);
					temporaryAlphabet.RemoveRange(letterDomain2 + 1, letterDomain1 - letterDomain2);
				}

				randomAnswer1 = Array.IndexOf(alphabet, temporaryAlphabet[UnityEngine.Random.Range(0,temporaryAlphabet.Count)]);
				randomAnswer2 = Array.IndexOf(alphabet, temporaryAlphabet[UnityEngine.Random.Range(0,temporaryAlphabet.Count)]);

				 buttonIndex = UnityEngine.Random.Range(1, 4);
               if (buttonIndex == 1){
                   buttonTop.text = alphabet[randomAnswer1];
                   buttonIndex = UnityEngine.Random.Range(1, 3);
                   if (buttonIndex == 1){
                   buttonMiddle.text = alphabet[randomAnswer2];
                   buttonBottom.text = alphabet[answer];
                   }
                   else{
                       buttonBottom.text = alphabet[randomAnswer2];
                       buttonMiddle.text = alphabet[answer];
                   }
               }
               else if (buttonIndex == 2){
                   buttonMiddle.text = alphabet[randomAnswer1];
                   buttonIndex = UnityEngine.Random.Range(1, 3);
                   if (buttonIndex == 1){
                   buttonTop.text = alphabet[randomAnswer2];
                   buttonBottom.text = alphabet[answer];
                   }
                   else{
                       buttonBottom.text = alphabet[randomAnswer2];
                       buttonTop.text = alphabet[answer];
                   }
               }
               else {
                   buttonBottom.text = alphabet[randomAnswer1];
                   buttonIndex = UnityEngine.Random.Range(1, 3);
                   if (buttonIndex == 1){
                   buttonTop.text = alphabet[randomAnswer2];
                   buttonMiddle.text = alphabet[answer];
                   }
                   else{
                       buttonMiddle.text = alphabet[randomAnswer2];
                       buttonTop.text = alphabet[answer];
                   }
               }
			Debug.Log("[Signal Driveway #" + moduleId + "] Your answer letter is " + alphabet[answer]);
			Debug.Log("[Signal Driveway #" + moduleId + "] Your two random answers are " + alphabet[randomAnswer1] + " and " + alphabet[randomAnswer2]);
			}
		}	
}
