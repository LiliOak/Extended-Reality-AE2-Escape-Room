using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonLogic : MonoBehaviour
{
    public List<string> correctOrder = new List<string> { "buttonchest", "buttoncandle", "buttonbarrel"};
    public List<string> playerSequence = new List<string>();

    public openChest prize;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ButtonPressed(string buttonName) {
        playerSequence.Add(buttonName);
        if (playerSequence.Count > correctOrder.Count) {
            ResetSequence();
            return;
        }

        for (int i=0; i < playerSequence.Count; i++) {
            if (playerSequence[i] != correctOrder[i]) {
                ResetSequence();
                return;
            }
        }

        if (playerSequence.Count == correctOrder.Count) {
            TriggerPrize();
            ResetSequence();
        }
    }

    private void ResetSequence() {
        playerSequence.Clear();
    }

    private void TriggerPrize() {
        var openChestScript = prize.GetComponent<openChest>();
        if (openChestScript != null) {
            openChestScript.TriggerOpen();
        }
    }
}
