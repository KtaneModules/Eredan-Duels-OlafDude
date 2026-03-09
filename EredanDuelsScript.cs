using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using KModkit; 

public class EredanDuelsScript : MonoBehaviour {

	//globals
    public KMBombInfo bomb;
    public KMAudio Audio;

	//selectables
	public KMSelectable Fight;
	public KMSelectable Reroll;

	//materials
	public Sprite[] diceSprites; 
	public Sprite[] champSprites; 

	//renderers
	public SpriteRenderer[] diceDisps;
	public SpriteRenderer[] champDisps;
	public SpriteRenderer[] skillCosts;

	//text
	public TextMesh[] skillsText;
	public TextMesh[] damageCounters; 
	public TextMesh[] orders; 
	public TextMesh[] strengths; 
	public Material whiteMat; 
	public Material greenMat; 
	public Material redMat; 
	public TextMesh finalFight; 
	public GameObject[] skills;

	//skill activation
	int[] champOrder = new int[2]; 
	int[][] skillOrders = {
		new int[12]{-1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1},
		new int[12]{-1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1}
	}; 
	int[] hitCount = new int[2]; 
	int[] actCount = new int[2]; 
	bool[] convert = new bool[2]; 
	bool cooldown; //activating a skill
	bool cooldown2; //updating strength
	bool cooldown3; //highlighting skill text green / white
	bool cooldown4; //receiving damage
	bool cooldown5; //performing final fight
	bool cooldown6; //converting to grey dice
	bool cooldown7; //berserk strength update 
	bool pressed; 

	//actions
	private string[] actionNames = {"Hit","Heal","BS","Crush","DS","FB","LN","LD","Shock","Smite","STR+"};
	int[][] num = {
		new int[3],
		new int[3]
	};
	int[] numStrike = new int[2]; 

	//modifiers
	private string[] modNames = {"","BERS","BLE","op BRN","CRIT","Dodge","op ELEC","POW","RES","RIP","Shield","Stench"};
	private int[][] modifiers = {
		new int[12],
		new int[12]
	};
	int[] firstStrengths = new int[2]; 

	//Mage: FB, LN | Fighter: Strength+, Crush | Berserker: Strength+, Crush, DS | Cleric: Heal, LD, LN, Smite | Mar: BS, DS
	//Guem: -- | Ani: Strength+, Crush, DS | Construct: Strength+, LN, Crush | Wood: Heal, BS, LD | Hum: -- | Sol: Strength+, Crush, DS | Und: DS, LD | Frost: -- 
	//Mage: PWR, ELEC, BRN | Fighter: Crit, DDG, Rip | Bers: BER, Crit, Rip, Stench | Cleric: BLE, RES, Shield | Mar: Crit, Dodge, BRN 
	//Guem: PWR | Ani: BER, Stench | Construct: ELEC, PWR, RES, Shield | Wood: BLE, DDG, Stench | Hum: -- | Dem: PWR, BRN | Sol: BER, Rip | Und: Stench | Frost
	//[0Hit, 1Heal, 2BS, 3Crush, 4DS, 5FB, 6LN, 7LD, 8Shock, 9Smite, 10Str+]
	//[0str, 1ber, 2ble, 3brn, 4cri, 5ddg, 6elec, 7pwr, 8res, 9rip, 10shield, 11stench]

	//champions
	private int champIndex; 
	private int[] chosenChamp = new int[2];
	private string[][] champCats = { //Name, clan, class, race
		new string[]{"","Abyssien","Akra","Behem","Breor","Dimizar","Dionaea","Doloreann","Dumpty","Enguerrand","Faceless","Duke","Jon","Kaes","Karrie","Kebek","Kime","Kokrem","Kuro","Beanle","Laelyse","Pilkim","Mei","Nadarya","Ouait","Ozymandias","Mylad","Rargnor","Selene","Shana","Tachyon","Announcer","Sachem","Mahamoud"},
		new string[]{"","z","merc","pi","noz","neh","sap","temp","merc","av","z","av","pi","av","neh","nom","k","ice","k","ice","ice","noz","k","noz","neh","nom","pi","sap","z","merc","temp","temp","sap","nom"},
		new string[]{"","mage","bers","fight","fight","mage","fight","mage","bers","fight","bers","cleric","mar","fight","cleric","fight","mar","bers","mar","cleric","mage","mage","mar","mar","fight","cleric","mage","bers","mar","mar","mage","cleric","mage","fight"},
		new string[]{"","guem","ani","construct","guem","guem","wood","hum","construct","hum","sol","hum","und","hum","und","hum","hum","frost","guem","frost","frost","hum","guem","hum","und","guem","guem","sol","guem","hum","hum","guem","wood","hum"}
	};

	//dice
	private int diceIndex;
	private string[] colors = {"Red","Blue","Yellow","Grey"};
	private int[][] diceBanks = new int[2][];
	private int[][] diceColors = new int[2][]; 
	private bool[][] doubleSkillBool = {
		new bool[3],
		new bool[3]
	};

	//activation totals
	int[][] numAct = {
		new int[3],
		new int[3]
	}; 
	int[] lColors = new int[4];
	int[] rColors = new int[4]; 

	//damage
	private int[] damage = new int[2];
	private bool hit; 
	
	//logging
    static int moduleIdCounter = 1;
    int moduleId;
	int[][] totalCostIndex = {
		new int[]{4,4,4,4,4,4},
		new int[]{4,4,4,4,4,4}
	};
	string[][] costMessages = {
		new string[3],
		new string[3]
	};
	bool start; 
	string[] times = {"1st", "2nd","3rd","4th","5th","6th"};
	bool solved; 
	bool stage; 
	int rerolls; 
	bool rerolling = false; 
	bool whack = false; 
	string[] strikeSound = {"sword1", "sword2","sword3","sword4","sword5"};
	int round; 


	void Awake(){
        moduleId = moduleIdCounter++;
		Fight.OnInteract += delegate () {FightPress(); return false;};
		Reroll.OnInteract += delegate () {RerollPress(); return false;};
	}

	void Start (){
		foreach (SpriteRenderer sprit in diceDisps){
			sprit.gameObject.transform.localEulerAngles = new Vector3(0, -180, 0);
			sprit.gameObject.transform.localScale = new Vector3(0.175f, 0.25f, 1000);
			//sprit.gameObject.SetActive(true); 
		}
		foreach (GameObject skill in skills){
			skill.gameObject.SetActive(true); 
		}
		round = 0; 
		finalFight.gameObject.SetActive(false); 
		solved = false;
		whack = false;  
		pressed = false; 
		start = true; 
		cooldown = false; 
		cooldown2 = false; 
		cooldown3 = false;
		cooldown4 = false; 
		cooldown5 = false; 
		damageCounters[0].text = "0"; 
		damageCounters[0].color = Color.yellow; 
		damageCounters[1].text = "0"; 
		damageCounters[1].color = Color.yellow; 
		if (!rerolling){
			rerolls = 0; 
			foreach (SpriteRenderer sprit in skillCosts){
				sprit.gameObject.SetActive(true); 
			}
			RandomizeChamps();
			RandomizeOrder();  
			RandomizeCosts();
			SetStrength(); 
			RandomizeSkills();
			RandomizeDice(0);
			RandomizeDice(1);
			TallyHits(); 
			for (int index = 0; index < 2; index++){
				while (actCount[index] < 4 || numAct[index][0] < 1 || numAct[index][1] < 1 || numAct[index][2] < 1){
					RandomizeDice(index); 
					TallyHits(); 
				}
				Debug.LogFormat("[Eredan Duels #{0}] [Setup] {5}'s dice are: {1} Red, {2} Blue, {3} Yellow, and {4} Grey.", moduleId, diceColors[index][0], diceColors[index][1], diceColors[index][2],diceColors[index][3], champSprites[chosenChamp[index]].name);
			}
		}
		rerolling = false; 
		Debug.LogFormat("[Eredan Duels #{0}] [Setup] can activate this many skills per round | R1: {2}, R2: {3}, R3: {4}, FF: {5}.", moduleId, champSprites[chosenChamp[0]].name, numAct[0][0], numAct[0][1], numAct[0][2], numStrike[0]);
		Debug.LogFormat("[Eredan Duels #{0}] [Setup] can activate this many skills per round | R1: {2}, R2: {3}, R3: {4}, FF: {5}.", moduleId, champSprites[chosenChamp[1]].name, numAct[1][0], numAct[1][1], numAct[1][2], numStrike[1]);
		start = false; 
	}
	
	void FightPress(){
		if (solved || pressed){return;}
		pressed = true; 
		Fight.AddInteractionPunch(0.7f);
		StartCoroutine(ButtonPress(0)); 
		Debug.LogFormat("[Eredan Duels #{0}] Pressed Fight! Begin the duel!", moduleId);
		StartCoroutine(Duel(0));
	}

	void RerollPress(){
		if (solved || pressed){return;}
		pressed = true; 
		Reroll.AddInteractionPunch(0.7f); 
		StartCoroutine(ButtonPress(1)); 
		Debug.LogFormat("[Eredan Duels #{0}] Pressed Reroll! Begin the duel!", moduleId);
		StartCoroutine(Duel(1)); 
	}

	IEnumerator ButtonPress(int buttonIndex){
		int it = 0; 
		switch (buttonIndex){
			case 0:
				while (it < 16){
					Fight.gameObject.transform.position += new Vector3(0, -0.0002f);
					it++; 
					yield return null; 
				}
				while (it < 48){
					Fight.gameObject.transform.position -= new Vector3(0, -0.0001f);
					it++; 
					yield return null; 
				}
			break;
			case 1: 
				while (it < 16){
					Reroll.gameObject.transform.position += new Vector3(0, -0.0002f);
					it++; 
					yield return null; 
				}
				while (it < 48){
					Reroll.gameObject.transform.position -= new Vector3(0, -0.0001f);
					it++; 
					yield return null; 
				}
			break; 
		}
	}

	void RandomizeChamps(){
		int chosen = -1; 
		for (int i = 0; i < 2; i++){
			champIndex = UnityEngine.Random.Range(1, champSprites.Length);
			while (chosen == champIndex){
				champIndex = UnityEngine.Random.Range(1, champSprites.Length);
			}
			chosen = champIndex; 
			chosenChamp[i] = champIndex;
			champDisps[i].sprite = champSprites[chosenChamp[i]];
		}
		Debug.LogFormat("[Eredan Duels #{0}] [Setup] The two warriors are {1} (Guem) and {2} (Solar).", moduleId, champSprites[chosenChamp[0]].name, champSprites[chosenChamp[1]].name);
	}

	void RandomizeOrder(){
		int ord1 = UnityEngine.Random.Range(0, 2); 
		string[] orderMessages = {"1st", "2nd"}; 
		champOrder[0] = ord1; 
		orders[0].text = orderMessages[ord1]; 
		champOrder[1] = (ord1+1)%2;
		orders[1].text = orderMessages[(ord1+1) % 2]; 
		Debug.LogFormat("[Eredan Duels #{0}] [Setup] {1} is going {2}, and {3} is going {4}.", moduleId, champSprites[chosenChamp[0]].name, orders[0].text, champSprites[chosenChamp[1]].name, orders[1].text);
	}

	void RandomizeCosts(){
		bool[][] costColorBool = {
			new bool[4],
			new bool[4]
		};
		int tries = 0;  
		int costNum; 
		int[] costIndex = new int[2]; 
		for (int index = 0; index < 2; index++){
			for (int i = 0; i < 3; i++){
				costIndex[0] = 4; costIndex[1] = 4; 
				int rand = UnityEngine.Random.Range(0, 101); 
				if (rand <= 60){costNum = 1;}
				else {costNum = 2;} //40% chance to make a double cost skill
				int j = 0; 
				while (j < costNum){ //choosing the color cost 
					costIndex[j] = UnityEngine.Random.Range(0, 3);
					while (!costColorBool[index][2]){
						costIndex[j] = UnityEngine.Random.Range(0, 3);
						if (tries == 2 || costIndex[j] == 2){tries = 0; break;}
						tries++;
					}
					while (!costColorBool[index][1]){
						costIndex[j] = UnityEngine.Random.Range(0, 3);
						if (tries == 2 || costIndex[j] == 1){tries = 0; break;}
						tries++; 
					}
					while (!costColorBool[index][0]){
						costIndex[j] = UnityEngine.Random.Range(0, 3);
						if (tries == 2 || costIndex[j] == 0){tries = 0; break;}
						tries++;
					}
					costColorBool[index][costIndex[j]] = true;
					j++; 
				} 

				if (costIndex[1] != 4){
					while (costIndex[0] > costIndex[1]){
						int temp1 = costIndex[0]; 
						int temp2 = costIndex[1];
						costIndex[0] = temp2; 
						costIndex[1] = temp1; 
					} //makes order red, blue, yellow in order if its a double cost 
				}

				switch (index){
					case 0:
						skillCosts[i].sprite = diceSprites[costIndex[0]];
						if (costIndex[1] != 4){//1st hero, double
							skillCosts[i+3].sprite = diceSprites[costIndex[1]]; 
							doubleSkillBool[0][i] = true;
						}
						else{
							skillCosts[i+3].gameObject.SetActive(false); //1st hero, single
						}
					break; 

					case 1:
						skillCosts[i+6].sprite = diceSprites[costIndex[0]];
						if (costIndex[1] != 4){//2nd hero, double
							skillCosts[i+9].sprite = diceSprites[costIndex[1]]; 
							doubleSkillBool[index][i] = true;
						}
						else {
							skillCosts[i+9].gameObject.SetActive(false); //2nd hero, single
							
						}
						
					break; 
				}

				totalCostIndex[index][i] = costIndex[0]; 
				totalCostIndex[index][i+3] = costIndex[1];
				
				string temp = colors[totalCostIndex[index][i]]; 
				if (doubleSkillBool[index][i]){
					if (totalCostIndex[index][i+3] == totalCostIndex[index][i]){
						temp = "2x " + temp; 
					}
					else{
						temp = temp + "/" + colors[totalCostIndex[index][i+3]]; 
					}
				}
				costMessages[index][i] = temp; 
			} 
		}
		Debug.LogFormat("[Eredan Duels #{0}] [Setup] {1}'s skill costs in ascending skill round order: {2}, {3}, and {4}.", moduleId, champSprites[chosenChamp[0]].name, costMessages[0][0], costMessages[0][1], costMessages[0][2]);
		Debug.LogFormat("[Eredan Duels #{0}] [Setup] {1}'s skill costs in ascending skill round order: {2}, {3}, and {4}.", moduleId, champSprites[chosenChamp[1]].name, costMessages[1][0], costMessages[1][1], costMessages[1][2]);
		
	}

	void SetStrength(){
		modifiers[0][0] = 0; 
		modifiers[1][0] = 0; 
		int[] x1 = new int[2];
		int[] x2 = new int[2]; 
		string[] a = {champCats[2][chosenChamp[0]], champCats[2][chosenChamp[1]]};
		string[] b = {champCats[3][chosenChamp[0]], champCats[3][chosenChamp[1]]};

		if (a[0] == "fight" || a[0] == "bers" || b[0] == "ani" || b[0] == "construct" || b[0] == "sol"){
			x1[0] = 250;
			x2[0] = 700; 
		}
		else {
			x1[0] = 50; 
			x2[0] = 250; 
		}
		if (a[1] == "fight" || a[1] == "bers" || b[1] == "ani" || b[1] == "construct" || b[1] == "sol"){
			x1[1] = 250;
			x2[1] = 700; 
		}
		else {
			x1[1] = 50;
			x2[1] = 250; 
		}
		Convert.ToInt32(Math.Round(UnityEngine.Random.Range(500, 1500) / 50.0)*50.0); 
		Strength(0,	Convert.ToInt32(Math.Round(UnityEngine.Random.Range(x1[0], x2[0])/25.0)*25.0));
		firstStrengths[0] = modifiers[0][0]; 
		Strength(1, Convert.ToInt32(Math.Round(UnityEngine.Random.Range(x1[1], x2[1])/25.0)*25.0));
		firstStrengths[1] = modifiers[1][0]; 
		Debug.LogFormat("[Eredan Arena #{0}] [Setup] {1}'s strength is {2}, and {3}'s strength is {4}.", moduleId, champSprites[chosenChamp[0]].name, modifiers[0][0], champSprites[chosenChamp[1]].name, modifiers[1][0]);
	}

	void RandomizeSkills(){
		
		bool[][] actHist = {
			new bool[11],
			new bool[11]
		};
		bool[][] modHist= {
			new bool[12],
			new bool[12]
		};
		for (int index = 0; index < 2; index++){ //repeat for each warrior
			for (int i = 0; i < 3; i++){ //one for each stage  
				int actionIndex = -1; 
				int modIndex = -1; 
				int it = 0; 
				int it2 = 0; 
				bool act = false; 
				if ((i > 0 && hitCount[index] < 1) || (i > 1 && hitCount[index] < 2)){
					act = true; 
				}
				else {
					if(UnityEngine.Random.Range(0,100) > 40){act = true;}
				}
				while (act){
					it2 = 0; 
					actionIndex = UnityEngine.Random.Range(0, 11); 
					while(actHist[index][actionIndex] && it2 < 4){ //chance of repeating the same skill name 
						actionIndex = UnityEngine.Random.Range(0, 11); 
						it2++;
					}
					bool valid = ValidateSkill(index, actionIndex, it, i);
					if (valid){
						actHist[index][actionIndex] = true; 
						break;
					} //checks if that skill works for this warrior 
					it++; 
				}
				while (!act){
					modIndex = UnityEngine.Random.Range(1, 12); 
					while(modHist[index][modIndex]&& it < 4){
						modIndex = UnityEngine.Random.Range(1,12); 
						it++; 
					}
					bool valid = ValidateMod(index, modIndex, it, i);
					if (valid){
						modHist[index][modIndex] = true; 
						break;
					} //checks if that mod works for this warrior 
					it++; 
				}
				if (act){
					int check = UnityEngine.Random.Range(0,100); 
					if(check > 75 && actionIndex != 10){num[index][i] = 1;}
					if(check > 95 && actionIndex != 10){num[index][i] = 2;}
					skillOrders[index][4*i] = actionIndex;
					skillOrders[index][1+4*i] = ChooseX(actionIndex, -1, index, i, num[index][i]);
					if(i == 2){AssignConversion(index);} 
				}
				else {
					skillOrders[index][2+4*i] = modIndex;
					skillOrders[index][3+4*i] = ChooseX(-1, modIndex, index, i, num[index][i]); 
				}
				if (doubleSkillBool[index][i]){
					actionIndex = -1; 
					modIndex = -1; 
					it = 0; 
					act = !act; //makes it to where doubles always include one action and one mod
					/*/while (act){
						actionIndex = UnityEngine.Random.Range(0, 11); 
						bool valid = ValidateSkill(index, actionIndex, it, i);
						if (valid){
							//Debug.LogFormat("S{0} dub: Act {1}", i, actionIndex);
							break;} //checks if that skill works for this warrior 
						it++; 
					}/*/
					while (act){
						it2 = 0; 
						actionIndex = UnityEngine.Random.Range(0, 11); 
						while(actHist[index][actionIndex] && it2 < 4){
							actionIndex = UnityEngine.Random.Range(0, 11); 
							it2++;
						}
						bool valid = ValidateSkill(index, actionIndex, it, i);
						if (valid){
							actHist[index][actionIndex] = true; 
							break;
						} //checks if that skill works for this warrior 
						it++; 
					}	
					/*/while (!act){
						modIndex = UnityEngine.Random.Range(1, 12); 
						bool valid = ValidateMod(index, modIndex, it, i);
						if (valid){
							//Debug.LogFormat("S{0} dub: Mod {1}", i, modIndex);
							break;} //checks if that mod works for this warrior 
						it++; 
					}/*/
					while (!act){
						modIndex = UnityEngine.Random.Range(1, 12); 
						while(modHist[index][modIndex]&& it<7){
							modIndex = UnityEngine.Random.Range(1,12); 
							it++; 
						}
						bool valid = ValidateMod(index, modIndex, it, i);
						if (valid){
							modHist[index][modIndex] = true; 
							break;
						} //checks if that mod works for this warrior 
						it++; 
					}
					if (act){
						int check = UnityEngine.Random.Range(0,100); 
						if(check > 75 && actionIndex != 10){num[index][i] = 1;}
						if(check > 95 && actionIndex != 10){num[index][i] = 2;}
						skillOrders[index][4*i] = actionIndex;
						skillOrders[index][1+4*i] = ChooseX(actionIndex, -1, index, i, num[index][i]); 			
						if(i == 2){AssignConversion(index);}			
					}
					else {
						skillOrders[index][2+4*i] = modIndex;
						skillOrders[index][3+4*i] = ChooseX(-1, modIndex, index, i, num[index][i]); 
					}
				}
				string tempText = "";  
				if (skillOrders[index][4*i] != -1){
					tempText += ", ";
					if (num[index][i] == 1){
						tempText+= "2x ";
					}
					if (num[index][i] == 2){
						tempText += "3x "; 
					}
					tempText += actionNames[skillOrders[index][4*i]].ToString();
					tempText += " " +skillOrders[index][4*i+1].ToString();
				}
				if (skillOrders[index][2+4*i] != -1){
					tempText += ", " + modNames[skillOrders[index][2+4*i]].ToString(); 
					tempText += " " + skillOrders[index][3+4*i].ToString(); 
				}
				if (i == 2 && convert[index]){
					if (doubleSkillBool[index][i]){
						tempText += ", \n Convert"; 
					}
					else{
						tempText += ", Convert"; 
					}
				}
				skillsText[3*index+i].text = tempText.TrimStart(',');  
				if (doubleSkillBool[index][i] || convert[index]){ 
					skillsText[3*index+i].gameObject.transform.localScale = new Vector3(0.7f, 0.37f, 1);
				}
				else {skillsText[3*index+i].gameObject.transform.localScale = new Vector3(1.0f, 0.37f, 1);}
			}
		}
	}

	void RandomizeDice(int index){
		lColors = new int[4];
		rColors = new int[4];
		int[] lDice = new int[6]; 
		int[] rDice = new int[6]; 
		
		for (int i = 0; i < 6; i++){
			diceIndex = UnityEngine.Random.Range(0, diceSprites.Length);
			int k = 0;
			switch (index){
				case 0:
					while (lColors[2]<1){
						diceIndex = UnityEngine.Random.Range(0, diceSprites.Length);
						k++; 
						if (k == 2 || diceIndex == 1){k = 0; break;}
					}
					while (lColors[1]<1){
						diceIndex = UnityEngine.Random.Range(0, diceSprites.Length);
						k++; 
						if (k == 2 || diceIndex == 2){k = 0; break;}
					}
					while (lColors[0]<2){
						diceIndex = UnityEngine.Random.Range(0, diceSprites.Length);
						k++; 
						if (k == 3 || diceIndex == 0){k = 0; break;}
					}
					lColors[diceIndex]++; 
					lDice[i] = diceIndex; 
				break;
				case 1:
					while (rColors[2]<1){
						diceIndex = UnityEngine.Random.Range(0, diceSprites.Length);
						k++; 
						if (k == 2 || diceIndex == 1){k = 0; break;}
					}
					while (rColors[1]<1){
						diceIndex = UnityEngine.Random.Range(0, diceSprites.Length);
						k++; 
						if (k == 2 || diceIndex == 2){k = 0; break;}
					}
					while (rColors[0]<2){
						diceIndex = UnityEngine.Random.Range(0, diceSprites.Length);
						k++; 
						if (k == 3 || diceIndex == 0){k = 0; break;}
					}
					rColors[diceIndex]++;
					rDice[i] = diceIndex;
				break; 
			}
		}
		if (index == 0){
			diceBanks[index] = lDice;
			diceColors[index] = lColors; 
			}
		else {
			diceBanks[index] = rDice; 
			diceColors[index] = rColors; 
			}
		for (int j = 0; j < 6; j++){
			if (index == 0){diceDisps[j].sprite = diceSprites[diceBanks[index][j]];}
			else{diceDisps[j+6].sprite = diceSprites[diceBanks[index][j]];}
		}
	}

	void TallyHits(){
		for (int index = 0; index < 2; index++){
			for (int i = 0; i < 3; i++){//total cost index tallies the colors required in each round, lcolors/rcolors tell how much a given color exist in a warrior's bank
				int num1 = 0; 
				int num2 = 0; 
				bool dub = false; 
				if (totalCostIndex[index][i]==totalCostIndex[index][i+3]){
					dub = true; 
				}
				if (totalCostIndex[index][i+3] == 4){
					while(num2 < diceColors[index][totalCostIndex[index][i]]){
						num2++;
					} 
				}
				else{
					if (dub){
						bool lol = true; 
						while(num1 < diceColors[index][totalCostIndex[index][i]]){
							num1++;
							lol = !lol;
							if (lol){
								num2++;
							}
						}
					}
					else{
						while(num1 < diceColors[index][totalCostIndex[index][i]] && num2 < diceColors[index][totalCostIndex[index][i+3]]){
							num1++; 
							num2++; 
						}
					}	
				}
				numAct[index][i] = num2;		
			}
			if (convert[index]){
				if(doubleSkillBool[index][2]){
					numStrike[index] = 2*numAct[index][2] + diceColors[index][3]; 
				}
				else{
					numStrike[index] = numAct[index][2] + diceColors[index][3]; 
				}
			}
			else{
				numStrike[index] = diceColors[index][3]; 
			}
			actCount[index] = numAct[index][0]+numAct[index][1]+numAct[index][2]; 
		}
	}

	bool ValidateSkill(int index, int act, int it, int stage){
		bool valid = false; 
		switch(champCats[2][chosenChamp[index]]){
			case "mage":
				if (act == 5 || act == 6){valid = true;}
			break;
			case "fight":
				if (act == 3 || act == 10){valid = true;}
			break;
			case "bers":
				if (act == 3 || act == 4 || act == 10){valid = true;}
			break;
			case "cleric":
				if (act == 1 || act == 6 || act == 7 || act == 9){valid = true;}
			break;
			case "mar":
				if (act == 2 || act == 4){valid = true;}
			break; 
			default:
			break; 
		}//Guem: -- | Ani: Strength+, Crush, DS | Construct: Strength+, LN, Crush | Wood: Heal, BS, LD | Hum: -- | Sol: Strength+, Crush, DS | Und: DS, LD | Frost: -- 
		//[0Hit, 1Heal, 2BS, 3Crush, 4DS, 5FB, 6LN, 7LD, 8Shock, 9Smite, 10Str+]
		switch(champCats[3][chosenChamp[index]]){
			case "ani":
				if (act == 3 || act == 4 || act == 10){valid = true;}
			break;
			case "construct":
				if (act == 3 || act == 6 || act == 10){valid = true;}
			break;
			case "wood":
				if (act ==  1 || act == 2 || act == 7){valid = true;}
			break;
			case "sol":
				if (act ==  3 || act == 4 || act == 10){valid = true;}
			break;
			case "und":
				if (act ==  4 || act == 7){valid = true;}
			break; 
			default:
			break;
		}
		if (it > 1 && (act == 0 || act == 8)){
			valid = true; 
		}
		if (it > 6){valid = true;}
		if (act != 10 && act != 1 && valid){
			hitCount[index]++; 
		}
		if ((stage > 0 && hitCount[index] < 1) || (stage > 1 && hitCount[index] < 2)){
			valid = false; 
		}
		return valid; 
	}

	bool ValidateMod(int index, int mod, int it, int stage){
		bool valid = false; 
		switch(champCats[2][chosenChamp[index]]){
			case "mage":
				if (mod == 7 || mod == 6 || mod == 3){valid = true;}
			break;
			case "fight":
				if (mod == 4 || mod == 5 || mod ==  9 || mod == 10){valid = true;}
			break;
			case "bers":
				if (mod == 1 || mod ==  4 || mod == 9 || mod == 11){valid = true;}
			break;
			case "cleric":
				if (mod == 2 || mod == 8 || mod == 10){valid = true;}
			break;
			case "mar":
				if (mod == 3 || mod == 4 || mod == 5){valid = true;}
			break; 
			default:
			break; 
		}
		//[0str, 1ber, 2ble, 3brn, 4cri, 5ddg, 6elec, 7pwr, 8res, 9rip, 10shield, 11stench]
		//Mage: PWR, ELEC, BRN | Fighter: Crit, DDG, Rip, Shield | Bers: BER, Crit, Rip, Stench | Cleric: BLE, RES, Shield | Mar: Crit, Dodge, op Burn
		//Guem: PWR | Ani: BER, Stench | Construct: ELEC, PWR, RES, Shield | Wood: BLE, DDG, Stench | Hum: -- | Dem: PWR, BRN | Sol: BER, Rip | Und: Stench | Frost
		switch(champCats[3][chosenChamp[index]]){
			case "guem":
				if (mod == 7){valid = true;}
			break;
			case "ani":
				if (mod == 1 || mod == 11){valid = true;}
			break;
			case "construct":
				if (mod == 6 || mod == 7 || mod == 8 || mod == 10){valid = true;}
			break;
			case "wood":
				if (mod == 2 || mod == 5 || mod == 11){valid = true;}
			break;
			case "dem":
				if (mod == 3 || mod == 7){valid = true;}
			break;
			case "sol":
				if (mod == 1 || mod == 9){valid = true;}
			break;
			case "und":
				if (mod == 11){valid = true;}
			break; 
			default:
			break;
		}
		if (it > 1 && (mod == 4 || mod == 5 || mod == 7 || mod == 10)){valid = true;}
		if (it > 5){valid = true;}
		return valid; 
	}

	int ChooseX(int actIndex, int modIndex, int index, int stage, int k){
		int X = 0; 
		switch(actIndex){
			case -1:
			break;
			case 4: 
				X = Convert.ToInt32(Math.Round(UnityEngine.Random.Range(750, 1500) / 50.0)*50.0); 
			break;
			case 9:
				X = UnityEngine.Random.Range(1, 4); 
			break;
			case 10:
				X = Convert.ToInt32(Math.Round(UnityEngine.Random.Range(100, 350) / 25.0)*25.0);
			break;
			default:
				X = Convert.ToInt32(Math.Round(UnityEngine.Random.Range(500, 1000) / 50.0)*50.0); 
			break;
		}
		switch(modIndex){
			case -1:
			break;
			case 4:
				X = UnityEngine.Random.Range(1, 3); 
			break;
			case 5: 
				X = UnityEngine.Random.Range(1, 3); 
			break;
			case 9: 
				X = UnityEngine.Random.Range(1, 3); 
			break;
			case 10:
				X = Convert.ToInt32(Math.Round(UnityEngine.Random.Range(400, 1000) / 50.0)*50.0);
			break;
			default:
				X = Convert.ToInt32(Math.Round(UnityEngine.Random.Range(100, 350) / 25.0)*25.0);
			break;
		}
		if (actIndex != -1 && doubleSkillBool[index][stage]){
			if (actIndex == 9){X++;}
			else{X = Convert.ToInt32(Math.Round((X*1.5)/25.0)*25.0);}
		}
		if (actIndex != -1 && actIndex != 9){
			switch (k){
				case 0:
				break;
				case 1:
					X = Convert.ToInt32(Math.Round((X*0.75)/25.0)*25.0); 
				break;
				case 2: 
					X = Convert.ToInt32(Math.Round((X*0.5)/25.0)*25.0); 
				break; 
			}
		}
		if (modIndex != -1 && doubleSkillBool[index][stage]){
			if (modIndex != 4 && modIndex != 5 && modIndex != 9){
				X = Convert.ToInt32(Math.Round((X*1.5)/25.0)*25.0); 
			}
			else{
				X++; //increases dodge, crit, and riposte by 1
			}
		}
		return X; 
	}

	void AssignConversion(int index){
		int temp = UnityEngine.Random.Range(0, 100); 
		if (champCats[2][chosenChamp[index]] == "fight" || champCats[2][chosenChamp[index]] == "bers" || champCats[3][chosenChamp[index]] == "sol" ){
			convert[index] = true;
		}
		else if (champCats[2][chosenChamp[index]] == "mar" || champCats[3][chosenChamp[index]] == "ani" || champCats[3][chosenChamp[index]] == "construct"){
			if (temp < 70){convert[index] = true;}
		}
		else {
			if (temp < 30){convert[index] = true;}
		}
	}

	void Strength(int index, int x){
		modifiers[index][0] += x; 
		if (start){strengths[index].text = modifiers[index][0].ToString();}
		else {StartCoroutine(UpdateStrength(index, true));}
	}

	int Hit(int index, int skill, int x){
		int X = x; 
		int opIndex = (1-index)%2; 
		switch (skill){
			case 2: //Backstab
				modifiers[opIndex][0] = Round(modifiers[opIndex][0]-X/2);
				StartCoroutine(UpdateStrength(opIndex, false)); 
			break; 
			case 7: //Lifedrain
				Heal(index, X);
			break; 
			case 5: //Fireball
				modifiers[opIndex][3]+=Round(X/10);
				Debug.LogFormat("[Eredan Duels #{0}] [Round {4}] {1} gained {2} burning. ({3} total)", moduleId, champSprites[chosenChamp[opIndex]].name, Round(X/10), modifiers[opIndex][3], round);
			break;
			case 6: //Lightning
				modifiers[opIndex][6]+=Round(X/10);
				Debug.LogFormat("[Eredan Duels #{0}] [Round {4}] {1} gained {2} electrified. ({3} total)", moduleId, champSprites[chosenChamp[opIndex]].name, Round(X/10), modifiers[opIndex][6], round);				
			break; 
			default: break; 
		}	
		if (skill != 8){
			if (modifiers[index][7]>0){
				if (cooldown5){
					Debug.LogFormat("[Eredan Duels #{0}] [Final Fight] {1}'s power increases {2} to {3}.", moduleId, champSprites[chosenChamp[index]].name, X, X+modifiers[index][7]);
				}
				else{	
					Debug.LogFormat("[Eredan Duels #{0}] [Round {4}] {1}'s power increases {2} to {3}.", moduleId, champSprites[chosenChamp[index]].name, X, X+modifiers[index][7], round);
				}
				
			}
			X+=modifiers[index][7]; //Power
			if (modifiers[opIndex][6]>0){
				if (cooldown5){
					Debug.LogFormat("[Eredan Duels #{0}] [Final Fight] {1}'s electrified increases {2} to {3}.", moduleId, champSprites[chosenChamp[opIndex]].name, X, X+modifiers[opIndex][6]);
				}
				else{
					Debug.LogFormat("[Eredan Duels #{0}] [Round {4}] {1}'s electrified increases {2} to {3}.", moduleId, champSprites[chosenChamp[opIndex]].name, X, X+modifiers[opIndex][6], round);
				}
				
			}
			X+=modifiers[opIndex][6]; //Electrified
		}
		if (skill != 4 && skill != 8){
			if (modifiers[index][3]>0){
				if (cooldown5){
					Debug.LogFormat("[Eredan Duels #{0}] [Final Fight] {1}'s burning decreases {2} to {3}.", moduleId, champSprites[chosenChamp[index]].name, X, Round(X-modifiers[index][3]));
				}
				else{	
					Debug.LogFormat("[Eredan Duels #{0}] [Round {4}] {1}'s burning decreases {2} to {3}.", moduleId, champSprites[chosenChamp[index]].name, X, Round(X-modifiers[index][3]), round);
				}
				
			}
			X = Round(X-modifiers[index][3]); //Burning
		}
		switch (skill){
			case 3: //Crush
				if (modifiers[index][0] > modifiers[opIndex][0]){
					Debug.LogFormat("[Eredan Duels #{0}] [Round {4}] Crush increases {1} to {2} because {3} has superior strength.", moduleId, X, (int)Math.Floor(X*1.5), champSprites[chosenChamp[index]].name, round);
					X = (int)Math.Floor(X*1.5); 
				}
			break;
			case 4: //Death Stare
				Debug.LogFormat("[Eredan Duels #{0}] [Round {4}] {1} is decreased to {2} due to {3}'s strength.", moduleId, X, Round(X-modifiers[opIndex][0]), champSprites[chosenChamp[opIndex]].name, round);
				X = Round(X-modifiers[opIndex][0]);
			break;
			default: break;
		}
		if (modifiers[index][4] > 0 && skill != 8){
			if (cooldown5){
				Debug.LogFormat("[Eredan Duels #{0}] [Final Fight] {1}'s critical triggers, doubling {2} to {3}. ({4} remaining)", moduleId, champSprites[chosenChamp[index]].name, X, X*2, modifiers[index][4]-1);
			}
			else{
				Debug.LogFormat("[Eredan Duels #{0}] [Round {5}] {1}'s critical triggers, doubling {2} to {3}. ({4} remaining)", moduleId, champSprites[chosenChamp[index]].name, X, X*2, modifiers[index][4]-1, round);
			}
			X = X*2;
			modifiers[index][4]-=1; 
		}
		if (modifiers[opIndex][5] > 0 && skill != 8 && skill != 4){
			if (cooldown5){
				Debug.LogFormat("[Eredan Duels #{0}] [Final Fight] {1}'s dodge triggers, halving {2} to {3}. ({4} remaining)", moduleId, champSprites[chosenChamp[opIndex]].name, X, X/2, modifiers[opIndex][5]-1);
			}
			else{
				Debug.LogFormat("[Eredan Duels #{0}] [Round {5}] {1}'s dodge triggers, halving {2} to {3}. ({4} remaining)", moduleId, champSprites[chosenChamp[opIndex]].name, X, X/2, modifiers[opIndex][5]-1, round);
			}
			
			X = X/2;
			modifiers[opIndex][5]-=1; 
		}
		if (skill != 4){
			if (modifiers[opIndex][10]>X){
				if (cooldown5){
					Debug.LogFormat("[Eredan Duels #{0}] [Final Fight] {1}'s shield reduces {2} to 0. ({3} remaining)", moduleId, champSprites[chosenChamp[opIndex]].name, X, modifiers[opIndex][10]-X);
				}
				else{
					Debug.LogFormat("[Eredan Duels #{0}] [Round {4}] {1}'s shield reduces {2} to 0. ({3} remaining)", moduleId, champSprites[chosenChamp[opIndex]].name, X, modifiers[opIndex][10]-X, round);
				}
				
				modifiers[opIndex][10]-=X;
				X = 0;
			}
			else{
				if (modifiers[opIndex][10]>0){
					if (cooldown5){
						Debug.LogFormat("[Eredan Duels #{0}] [Final Fight] {1}'s shield reduces {2} to {3}. (0 remaining)", moduleId, champSprites[chosenChamp[opIndex]].name, X, X - modifiers[opIndex][10]);
					}
					else{
						Debug.LogFormat("[Eredan Duels #{0}] [Round {4}] {1}'s shield reduces {2} to {3}. (0 remaining)", moduleId, champSprites[chosenChamp[opIndex]].name, X, X - modifiers[opIndex][10], round);
					}
					
				}
				X-=modifiers[opIndex][10]; 
				modifiers[opIndex][10] = 0;
				if (modifiers[opIndex][8]>0 && skill != 8){
					if (cooldown5){
						Debug.LogFormat("[Eredan Duels #{0}] [Final Fight] {1}'s resilience reduces {2} to {3}.", moduleId, champSprites[chosenChamp[opIndex]].name, X, Round(X-modifiers[opIndex][8]));
					}
					else{
						Debug.LogFormat("[Eredan Duels #{0}] [Round {4}] {1}'s resilience reduces {2} to {3}.", moduleId, champSprites[chosenChamp[opIndex]].name, X, Round(X-modifiers[opIndex][8]), round);
					}
					X = Round(X-modifiers[opIndex][8]);
				}
			}
		}
		return (X);
	}

	void Heal(int index, int x){
		if(Round(damage[index]-x)>=0){
			if (cooldown5){
				Debug.LogFormat("[Eredan Duels #{0}] [Final Fight] {1} healed for {2}. ({3} total damage)", moduleId, champSprites[chosenChamp[index]].name, x-Round(x-damage[index]), Round(damage[index]-x)); 
			}
			else{
				Debug.LogFormat("[Eredan Duels #{0}] [Round {4}] {1} healed for {2}. ({3} total damage)", moduleId, champSprites[chosenChamp[index]].name, x-Round(x-damage[index]), Round(damage[index]-x), round); 
			}
		}
		damage[index] = Round(damage[index] - x);
		StartCoroutine(ReceiveDamage(index, damage[index], false));
	}

	int Smite(int index, int opIndex, int x){
		int y = Hit(index, 9, modifiers[opIndex][0]*x); 
		return (y); 
	} 
	
	void DealDamage(int index, int opIndex, int X){
		damage[opIndex] += X; 
		if (X>0){
			if (cooldown5){
				Debug.LogFormat("[Eredan Duels #{0}] [Final Fight] Dealt {1} damage to {2}. ({3} total damage)", moduleId, X, champSprites[chosenChamp[opIndex]].name, damage[opIndex]); 
			}
			else{
				Debug.LogFormat("[Eredan Duels #{0}] [Round {4}] Dealt {1} damage to {2}. ({3} total damage)", moduleId, X, champSprites[chosenChamp[opIndex]].name, damage[opIndex], round); 
			}
			hit = true; 
		}
		StartCoroutine(ReceiveDamage(opIndex, damage[opIndex], true));  
		if (hit){
			if (modifiers[opIndex][1]>0){ 
				cooldown7 = true;
				if (cooldown5){
					Debug.LogFormat("[Eredan Duels #{0}] [Final Fight] {1}'s berserk {2} triggers.", moduleId, champSprites[chosenChamp[opIndex]].name, modifiers[opIndex][1]); 
				}
				else{
					Debug.LogFormat("[Eredan Duels #{0}] [Round {3}] {1}'s berserk {2} triggers.", moduleId, champSprites[chosenChamp[opIndex]].name, modifiers[opIndex][1], round); 
				}
				Strength(opIndex, modifiers[opIndex][1]);
			}
			if (modifiers[index][2]>0){
				if (cooldown5){
					Debug.LogFormat("[Eredan Duels #{0}] [Final Fight] {1}'s blessing {2} triggers.", moduleId, champSprites[chosenChamp[index]].name, modifiers[index][2]); 
				}
				else{
					Debug.LogFormat("[Eredan Duels #{0}] [Round {3}] {1}'s blessing {2} triggers.", moduleId, champSprites[chosenChamp[index]].name, modifiers[index][2], round); 
				}
				Heal(index, modifiers[index][2]);
			}
		}
		if (!cooldown5){hit = false;}
	}

	IEnumerator ActivateSkill(int index, int sIndex, int x1, int mIndex, int x2, int num){
		while (cooldown7){yield return null;}
		cooldown = true; 
		int opIndex = (1-index)%2;
		//Stench
		if (modifiers[index][11] > 0){
			Debug.LogFormat("[Eredan Duels #{0}] [Round {3}] {1}'s stench {2} activated.", moduleId, champSprites[chosenChamp[index]].name, modifiers[index][11], round);
			modifiers[opIndex][0] = Round(modifiers[opIndex][0]-modifiers[index][11]);
			StartCoroutine(UpdateStrength(opIndex, false)); 
			while (cooldown2){yield return null;}
			yield return new WaitForSeconds(0.15f);
		}
		while (cooldown2){yield return null;}
		int iter = 0; 
		while(iter <= num && sIndex != -1){
			while(cooldown4){yield return null;}
			Debug.LogFormat("[Eredan Duels #{0}] [Round {4}] {1} performed {2} {3}.", moduleId, champSprites[chosenChamp[index]].name, actionNames[sIndex], x1, round);
			switch (sIndex){
				case 0: //Hit
					DealDamage(index, opIndex, Hit(index, 0, x1));
				break;
				case 1: //Heal
					Heal(index, x1);
				break;
				case 2: //Backstab
					DealDamage(index, opIndex, Hit(index, 2, x1));
				break;
				case 3: //Crush
					DealDamage(index, opIndex, Hit(index, 3, x1));
				break;
				case 4: //Death Stare
					DealDamage(index, opIndex, Hit(index, 4, x1));
				break;
				case 5: //Fireball 
					DealDamage(index, opIndex, Hit(index, 5, x1));
				break;
				case 6: //Lightning
					DealDamage(index, opIndex, Hit(index, 6, x1));
				break;
				case 7: //Lifedrain 
					DealDamage(index, opIndex, Hit(index, 7, x1));
				break;
				case 8: //Shock
					DealDamage(index, opIndex, Hit(index, 8, x1));
				break;
				case 9: //Smite
					DealDamage(index, opIndex, Smite(index, opIndex, x1));
				break;
				case 10: //Strength+
					while(cooldown2){yield return null;}
					Strength(index, x1);
				break;
				default:
				break;
				 
			} 
			yield return new WaitForSeconds(0.3f); //between each time a hit is dealt in one skill activation 
			iter++; 
		}
		if (mIndex == 6 || mIndex == 3){
			modifiers[opIndex][mIndex]+=x2; 
			if (mIndex == 3){
				Debug.LogFormat("[Eredan Duels #{0}] [Round {4}] {1} gained {2} burning. ({3} total)", moduleId, champSprites[chosenChamp[opIndex]].name, x2, modifiers[opIndex][mIndex], round);
			}
			else {
				Debug.LogFormat("[Eredan Duels #{0}] [Round {4}] {1} gained {2} electrified. ({3} total)", moduleId, champSprites[chosenChamp[opIndex]].name, x2, modifiers[opIndex][mIndex], round);
			}
		}
		else if (mIndex > 0 && mIndex != 6 && mIndex != 3){
			modifiers[index][mIndex]+=x2; 
		}
		if (mIndex != -1 && mIndex != 3 && mIndex != 6){Debug.LogFormat("[Eredan Duels #{0}] [Round {5}] {1} gained {2} {3}. ({4} total)", moduleId, champSprites[chosenChamp[index]].name, modNames[mIndex],x2, modifiers[index][mIndex], round);}
		cooldown = false; 
		yield break; 
	}

	IEnumerator Duel(int pressIndex){
		//Hero who goes first uses actions first
		int first = champOrder[0]; 
		int second = (1+first)%2;
		for (int s = 0; s < 3; s++){
			int it = 0; 
			round = s+1; 
			yield return new WaitForSeconds(0.45f); 
			StartCoroutine(ActiveColor(first, s, true)); 
			while (cooldown2 || cooldown3){yield return null;}
			while(it < numAct[first][s]){
				while (cooldown){yield return null;}
				Debug.LogFormat("[Eredan Duels #{0}] [Round {2}] {1} activated an ability for the {3} time.", moduleId, champSprites[chosenChamp[first]].name, round, times[it]);
				StartCoroutine(ActivateSkill(first, skillOrders[first][0+4*s], skillOrders[first][1+4*s], skillOrders[first][2+4*s], skillOrders[first][3+4*s], num[first][s]));
				if (s == 2 && convert[first]){
					while(cooldown || cooldown2 || cooldown4){yield return null;}
					int bruh;
					if (doubleSkillBool[first][2]){bruh = 2;}
					else{bruh = 1;}
					Debug.LogFormat("[Eredan Duels #{0}] [Round 3] {1} converted {2} dice to grey.", moduleId, champSprites[chosenChamp[first]].name, bruh);
					StartCoroutine(ConvertToGrey(first)); 
				}
				yield return new WaitForSeconds(0.45f); //between individual skill activations 
				while (cooldown6){yield return null;}
				it++; 
			}
			while (cooldown || cooldown2 || cooldown4){yield return null;}
			StartCoroutine(ActiveColor(first, s, false));
			while (cooldown2 || cooldown3){yield return null;}
			StartCoroutine(ActiveColor(second, s, true)); 
			while (cooldown2 || cooldown3){yield return null;}
			it = 0; 
			while (it < numAct[second][s]){
				while (cooldown){yield return null;}
				Debug.LogFormat("[Eredan Duels #{0}] [Round {2}] {1} activated an ability for the {3} time.", moduleId, champSprites[chosenChamp[second]].name, round, times[it]);
				StartCoroutine(ActivateSkill(second, skillOrders[second][0+4*s], skillOrders[second][1+4*s], skillOrders[second][2+4*s], skillOrders[second][3+4*s], num[second][s]));
				if (s == 2 && convert[second]){
					while(cooldown || cooldown2 || cooldown4){yield return null;}
					int bruh;
					if (doubleSkillBool[second][2]){bruh = 2;}
					else{bruh = 1;}
					Debug.LogFormat("[Eredan Duels #{0}] [Round 3] {1} converted {2} dice to grey.", moduleId, champSprites[chosenChamp[second]].name, bruh);
					StartCoroutine(ConvertToGrey(second)); 
				}
				yield return new WaitForSeconds(0.45f); 
				while (cooldown6){yield return null;}
				it++; 
			}
			while (cooldown || cooldown2 || cooldown4){yield return null;}
			StartCoroutine(ActiveColor(second, s, false));
			while (cooldown3){yield return null;}
		}
		yield return new WaitForSeconds(0.7f); //between skills and final fight 
		StartCoroutine(FinalFight(first));
		while (cooldown5){yield return null;}
		Debug.LogFormat("[Eredan Duels #{0}] The Duel has ended. {1} suffered {2} damage, and {3} suffered {4} damage.", moduleId, champSprites[chosenChamp[0]].name, damage[0], champSprites[chosenChamp[1]].name, damage[1]); 
		bool won; 
		if (damage[0]<damage[1]){won = true;} else{won = false;}
		if (won){ //would win the duel
			yield return new WaitForSeconds(0.2f); //between duel ending and damage counters changing colors 
			float it = 0f;   
			while (it < 200){
				yield return null;
				float delta = it/200;
				damageCounters[1].color = Color.Lerp(Color.yellow, Color.red, delta);
				damageCounters[0].color = Color.Lerp(Color.yellow, Color.green, delta);
				it++; 
			}
			yield return new WaitForSeconds(0.6f); //between damage counters changing colors and solve/strike registering 
			Debug.LogFormat("[Eredan Duels #{0}] {1} won the fight!", moduleId, champSprites[chosenChamp[0]].name);
			if (pressIndex == 0){
				Debug.LogFormat("[Eredan Duels #{0}] You correctly chose to Fight! Praise be to Guem!", moduleId);
				StartCoroutine(Solve());
			}
			else{
				Debug.LogFormat("[Eredan Duels #{0}] You incorrectly chose to Reroll! You let Guem down...", moduleId); 
				StartCoroutine(Strike()); 
			}
		}
		else{ //would lose the duel
			yield return new WaitForSeconds(0.2f); 
			float it = 0f;
			while (it < 200){
				yield return null;
				float delta = it/200;
				damageCounters[0].color = Color.Lerp(Color.yellow, Color.red, delta);
				damageCounters[1].color = Color.Lerp(Color.yellow, Color.green, delta); 
				it++;
			}
			yield return new WaitForSeconds(0.6f); 
			Debug.LogFormat("[Eredan Duels #{0}] {1} won the fight!", moduleId, champSprites[chosenChamp[1]].name); 
			if (pressIndex == 0){
				Debug.LogFormat("[Eredan Duels #{0}] You incorrectly chose to Fight! You let Guem down...", moduleId); 
				StartCoroutine(Strike()); 
			}
			else{
				rerolls++; 
				if (rerolls == 2){
					Debug.LogFormat("[Eredan Duels #{0}] You successfully chose to Reroll! 2 times! Praise be to Guem!", moduleId); 
					StartCoroutine(Solve()); 
				}
				else{
					Debug.LogFormat("[Eredan Duels #{0}] You correctly chose to Reroll for the {1} time! Reassess!", moduleId, times[rerolls-1]); 
					StartCoroutine(_Reroll()); 
				}
			}
		}
		yield break; 
	}

	IEnumerator FinalFight(int first){
		cooldown5 = true; 
		Debug.LogFormat("[Eredan Duels #{0}] The Final Fight began!", moduleId);
		skills[0].SetActive(false);
		skills[1].SetActive(false);  
		int f = 0; 
		Vector3 initScale = new Vector3(0f, 0f, 1.0f); 
		Vector3 _scaleChange = new Vector3(0.005f, 0.005f, 0f); 
		finalFight.gameObject.transform.localScale = initScale; 
		Audio.PlaySoundAtTransform("final", transform);
		yield return new WaitForSeconds(0.12f); //between skill ending and final fight text appearing 
		finalFight.text = "Final Fight!";
		finalFight.gameObject.SetActive(true); 
		while (f < 225){
			finalFight.gameObject.transform.localScale += _scaleChange; 
			float zOff = Mathf.Sin(f*0.126f)*7f; 
			finalFight.gameObject.transform.localEulerAngles = new Vector3(180.0f, 180.0f, 180.0f + zOff);
			f++; 
			yield return null; 
		}
		yield return new WaitForSeconds(0.25f); //time holding final fight text
		finalFight.gameObject.SetActive(false); 
		yield return new WaitForSeconds(0.05f); 
		skills[0].gameObject.SetActive(true);
		skills[1].gameObject.SetActive(true); 
		int second = (1+first)%2; 
		for (int i = 0; i < numStrike[first]; i++){
			yield return new WaitForSeconds(0.1f);  
			while(cooldown4){yield return null;}
			Debug.LogFormat("[Eredan Duels #{0}] [Final Fight] {1} performed Hit {2} for the {3} time.", moduleId, champSprites[chosenChamp[first]].name, modifiers[first][0], times[i]); 
			DealDamage(first, second, Hit(first, 0, modifiers[first][0]));
			if (modifiers[second][9] > 0 && hit){ //riposte trigger
				yield return new WaitForSeconds(0.3f); //time between being hit and triggering a riposte 
				while(cooldown4 || cooldown2){yield return null;}
				Debug.LogFormat("[Eredan Duels #{0}] [Final Fight] {1}'s riposte triggered. ({2} remaining)", moduleId, champSprites[chosenChamp[second]].name, modifiers[second][9]-1); 
				DealDamage(second, first, Hit(second, 0, modifiers[second][0]));
				modifiers[second][9]--; 
				hit = false;
			}
			while(cooldown4){yield return null;}
		}
		yield return new WaitForSeconds(0.4f); 
		for (int i = 0; i < numStrike[second]; i++){
			yield return new WaitForSeconds(0.1f); 
			while(cooldown4 || cooldown2){yield return null;}
			Debug.LogFormat("[Eredan Duels #{0}] {1} [Final Fight] performed Hit {2} for the {3} time.", moduleId, champSprites[chosenChamp[second]].name, modifiers[second][0], times[i]); 
			DealDamage(second, first, Hit(second, 0, modifiers[second][0]));
			if (modifiers[first][9] > 0 && hit){ //riposte trigger
				yield return new WaitForSeconds(0.3f); 
				while(cooldown4 || cooldown2){yield return null;}
				Debug.LogFormat("[Eredan Duels #{0}] [Final Fight] {1}'s riposte triggered. ({2} remaining)", moduleId, champSprites[chosenChamp[first]].name, modifiers[first][9]-1); 
				DealDamage(first, second, Hit(first, 0, modifiers[first][0]));
				modifiers[first][9]--; 
				hit = false;
			}
			while(cooldown4){yield return null;}
		}
		cooldown5 = false; 
		yield break; 
	}

	IEnumerator ReceiveDamage(int opIndex, int total, bool up){ 
		cooldown4 = true; 
		yield return new WaitForSeconds(0.15f); //before damage begins to be received 
		//while(cooldown2){yield return null;}
		float it = 0f; 
		damageCounters[opIndex].text = damage[opIndex].ToString(); 
		Vector3 change = new Vector3(0.0005f, 0.002f, 0f); 
		Vector3 scaleChange = new Vector3(0.0125f, 0.050f, 0f);  
		if (up){
			if (cooldown5){
				int rand = UnityEngine.Random.Range(0, strikeSound.Length);
				Audio.PlaySoundAtTransform(strikeSound[rand], transform);
			}
			else{
				Audio.PlaySoundAtTransform("hit", transform);
			}
		}
		else{
			Audio.PlaySoundAtTransform("heal", transform);
		}
		while (it < 46){
			yield return null;
			scaleChange -= change; 
			if (it < 23){
				float delta = it/23;
				if (up){
					damageCounters[opIndex].color = Color.Lerp(Color.yellow, Color.red, delta);
				}
				else{
					damageCounters[opIndex].color = Color.Lerp(Color.yellow, Color.green, delta);
				}
			}
			else{
				float delta = (it-23)/23;
				if (up){
					damageCounters[opIndex].color = Color.Lerp(Color.red, Color.yellow, delta);
				}
				else{
					damageCounters[opIndex].color = Color.Lerp(Color.green, Color.yellow, delta);
				}
			}
			damageCounters[opIndex].gameObject.transform.localScale += scaleChange; 
			it++; 
		}
		damageCounters[opIndex].gameObject.transform.localScale = new Vector3(0.55f, 3.0f, 1.0f);
		yield return new WaitForSeconds(0.15f); //after damage is received 
		cooldown4 = false; 
		yield break; 
	}

	IEnumerator UpdateStrength(int index, bool up){
		cooldown2 = true; 
		yield return new WaitForSeconds(0.35f); 
		float it = 0; 
		if (cooldown5){
			Debug.LogFormat("[Eredan Duels #{0}] [Final Fight] {1}'s strength is now {2}.", moduleId, champSprites[chosenChamp[index]].name, modifiers[index][0]);
		}
		else{
			Debug.LogFormat("[Eredan Duels #{0}] [Round {3}] {1}'s strength is now {2}.", moduleId, champSprites[chosenChamp[index]].name, modifiers[index][0], round);
		}
		strengths[index].text = modifiers[index][0].ToString();
		Vector3 change = new Vector3(0.0005f, 0.002f, 0f); 
		Vector3 scaleChange = new Vector3(0.0125f, 0.050f, 0f); 
		redMat.color = Color.white; 
		strengths[index].GetComponent<MeshRenderer>().material = redMat; 
		Audio.PlaySoundAtTransform("power", transform);
		while (it < 50){
			yield return null;
			if (it < 26){
				float delta = it/25;
				if (up){
					redMat.color = Color.Lerp(Color.white, Color.green, delta);
				}
				else{
					redMat.color = Color.Lerp(Color.white, Color.red, delta);
				}
			}
			else{
				float delta = (it-25)/25;
				if (up){
					redMat.color = Color.Lerp(Color.green, Color.white, delta);
				}
				else{
					redMat.color = Color.Lerp(Color.red, Color.white, delta);
				}
			}
			
			scaleChange -= change; 
			strengths[index].gameObject.transform.localScale += scaleChange; 
			it++; 
		}
		strengths[index].GetComponent<MeshRenderer>().material = whiteMat; 
		strengths[index].gameObject.transform.localScale = new Vector3(0.4f, 1.55f, 1.0f);
		cooldown2 = false; 
		cooldown7 = false;
		yield break; 
	}

	IEnumerator ConvertToGrey(int index){
		cooldown6 = true; 
		Vector3 scaleChange = new Vector3(-0.0035f, -0.005f, 0f);  
		int targetColor = totalCostIndex[index][2]; 
		int targetColor2 = totalCostIndex[index][5]; 
		int it = 0;
		int targ = -1;  
		int targ2 = -1; 
		for (int i = 0; i < 6; i++){
			if (diceDisps[i+6*index].sprite == diceSprites[targetColor]){
				targ = i+6*index; 
			}
		}
		if (doubleSkillBool[index][2]){
			for (int i = 0; i < 6; i++){
				if (diceDisps[i+6*index].sprite == diceSprites[targetColor2] && i+6*index != targ){
					targ2 = i+6*index; 
				}
			}
		}
		while (it < 100){
			yield return null;
			diceDisps[targ].gameObject.transform.localScale += scaleChange; 
			if (doubleSkillBool[index][2]){
				diceDisps[targ2].gameObject.transform.localScale += scaleChange; 
			}
			if (it == 60){
				diceDisps[targ].sprite = diceSprites[3]; 
				diceDisps[targ].gameObject.transform.localEulerAngles = new Vector3(0, 180, 180);
				if (doubleSkillBool[index][2]){
					diceDisps[targ2].sprite = diceSprites[3]; 
					diceDisps[targ2].gameObject.transform.localEulerAngles = new Vector3(0, 180, 180);
				}
			}
			it++; 
		}
		cooldown6 = false; 
		yield break; 
	}

	IEnumerator ActiveColor(int index, int s, bool active){
		cooldown3 = true; 
		greenMat.color = Color.white; 
		skillsText[3*index+s].GetComponent<MeshRenderer>().material = greenMat;
		float it = 0f; 
		while (it < 25){
			float delta = it/25; 
			if (active){
				greenMat.color = Color.Lerp(Color.white, Color.green, delta);
			}
			else {
				greenMat.color = Color.Lerp(Color.green, Color.white, delta);
			}
			it++; 
			yield return null; 
		}
		if (!active){
			skillsText[3*index+s].GetComponent<MeshRenderer>().material = whiteMat;
		}
		cooldown3 = false; 
		yield break; 
	}

	IEnumerator Solve(){
		if (stage){
			solved = true; 
			Audio.PlaySoundAtTransform("victory", transform);
			GetComponent<KMBombModule>().HandlePass();
		}
		else{
			stage = true;
			StartCoroutine(Restart()); 
		}
		yield break; 
	}

	IEnumerator Strike(){
		GetComponent<KMBombModule>().HandleStrike();
		StartCoroutine(Restart()); 
		yield break; 
	}

	IEnumerator Restart(){
		for (int i = 0; i < 2; i++){
			for (int j6 = 0; j6 < 6; j6++){
				totalCostIndex[i][j6] = 4; 
			}	
			for (int j12 = 0; j12 < 12; j12++){
				skillOrders[i][j12] = -1; 
				modifiers[i][j12] = 0; 
			}
			for (int j3 = 0; j3 < 3; j3++){
				doubleSkillBool[i][j3] = false; 
				numAct[i][j3] = 0; 
				costMessages[i][j3] = ""; 
			}
		}
		for (int j2 = 0; j2 < 2; j2++){
			hitCount[j2] = 0; 
			actCount[j2] = 0; 
			chosenChamp[j2] = 0; 
			damage[j2] = 0; 
		}
		int it = 0; 
		float wait = 0.015f; 
		float _wait = 0.020f; 
		StartCoroutine(FunText()); 
		int ind1 = UnityEngine.Random.Range(1, champSprites.Length);
		int ind2 = UnityEngine.Random.Range(1, champSprites.Length);
		int temp1; int temp2; 
		while (it < 25){
			Audio.PlaySoundAtTransform("reroll", transform);
			for (int j2 = 0; j2 < 12; j2++){
				diceDisps[j2].sprite = diceSprites[UnityEngine.Random.Range(0,4)]; 
			}
			champDisps[0].sprite = champSprites[ind1];
			champDisps[1].sprite = champSprites[ind2];
			temp1 = UnityEngine.Random.Range(1, champSprites.Length);
			temp2 = UnityEngine.Random.Range(1, champSprites.Length);
			while(temp1 == ind1 || temp2 == ind2 || temp1 == temp2){
				temp1 = UnityEngine.Random.Range(1, champSprites.Length);
				temp2 = UnityEngine.Random.Range(1, champSprites.Length);
			}
			ind1 = temp1; 
			ind2 = temp2; 
			wait+=_wait; 
			yield return new WaitForSeconds(wait);  
			it++;
		}
		whack = true; 
		yield return new WaitForSeconds(0.1f); 
		Start(); 
		yield break; 
	}

	IEnumerator FunText(){
		var chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789-=!@#$%^&*()_";
		while (!whack){
			for (int j = 0; j < skillsText.Length; j++){
				var stringChars = new char[UnityEngine.Random.Range(8, 14)];
				for (int i = 0; i < stringChars.Length; i++){
    				stringChars[i] = chars[UnityEngine.Random.Range(0, chars.Length)];
				}
				skillsText[j].gameObject.transform.localScale = new Vector3(1.0f, 0.37f, 1);
				skillsText[j].text = new String(stringChars); 
			}
			for (int j2 = 0; j2 < skillCosts.Length; j2++){
				skillCosts[j2].sprite = diceSprites[UnityEngine.Random.Range(0,3)]; 
			}
			skillCosts[UnityEngine.Random.Range(0, skillCosts.Length)].gameObject.SetActive(false); 
			skillCosts[UnityEngine.Random.Range(0, skillCosts.Length)].gameObject.SetActive(true);
			skillCosts[UnityEngine.Random.Range(0, skillCosts.Length)].gameObject.SetActive(true);
			strengths[0].text = UnityEngine.Random.Range(0,10000).ToString(); 
			strengths[1].text = UnityEngine.Random.Range(0,10000).ToString(); 
			yield return new WaitForSeconds(0.05f); 
		}
		yield break; 
		
	}

	IEnumerator _Reroll(){ 
		rerolling = true; 
		int[][] prevAct = {
			new int[3],
			new int[3]
		}; 
		for (int i = 0; i < 2; i++){
			for (int j3 = 0; j3 < 3; j3++){
				prevAct[i][j3] = numAct[i][j3];  
			}
		}
		for (int i = 0; i < 2; i++){
			for (int j3 = 0; j3 < 3; j3++){
				numAct[i][j3] = 0; 
			}
			for (int j12 = 0; j12 < 12; j12++){
				modifiers[i][j12] = 0; 
			}
		}
		float wait = 0.015f; 
		float _wait = 0.020f; 
		int k = 0; 
		while (k < 25){
			Audio.PlaySoundAtTransform("reroll", transform);
			for (int j2 = 0; j2 < 12; j2++){
				diceDisps[j2].sprite = diceSprites[UnityEngine.Random.Range(0,4)]; 
			}
			wait+=_wait; 
			yield return new WaitForSeconds(wait);  
			k++;
		}
		for (int i = 0; i<2; i++){
			hitCount[i] = 0;
			damage[i] = 0; 
			modifiers[i][0] = firstStrengths[i]; 
			strengths[i].text = firstStrengths[i].ToString(); 
			RandomizeDice(i);
		}
		TallyHits(); 
		for (int i = 0; i < 2; i++){
			while (actCount[i] < 4-i || numAct[i][0] < 1 || numAct[i][1] < 1 || numAct[i][2] < 1 || prevAct[i] == numAct[i]){
				RandomizeDice(i); 
				TallyHits(); 
			}
			Debug.LogFormat("[Eredan Duels #{0}] [Setup] {5}'s dice are: {1} Red, {2} Blue, {3} Yellow, and {4} Grey.", moduleId, diceColors[i][0], diceColors[i][1], diceColors[i][2],diceColors[i][3], champSprites[chosenChamp[i]].name);
		}
		damageCounters[0].text = "0";
		damageCounters[1].text = "0"; 
		Start(); 
		yield break; 
	}

	int Round(int x){
		if (x < 0){x=0;}
		return (x);
	}
}
