using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonScript : MonoBehaviour
{
    public ButtonLogic buttonLogic;
    public string buttonName;
    public void OnButtonPress() {
        if (buttonLogic != null) {
            buttonLogic.ButtonPressed(buttonName);
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
