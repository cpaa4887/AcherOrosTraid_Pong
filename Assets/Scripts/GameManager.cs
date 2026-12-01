using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
   
    public TextMeshProUGUI textMeshProUGUI;
    public int p1;
    public int p2;
    public SceneController sceneController;
    public string score;
    public AudioClip pointScoredSound;
    // Start is called before the first frame update
    void Start() 
    { 
         //Puntuaciones
        p1 = 0;
        p2 = 0;
        //en pantalla
       
    }
    



// Update is called once per frame
    void Update()
    {
       
    }
    public void UpdatePointsText()
    {
        score = p1 + "/" + p2;
        textMeshProUGUI.text = score;
    }



}



