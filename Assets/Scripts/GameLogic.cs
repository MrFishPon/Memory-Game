using UnityEngine;
using System.Collections.Generic;
using System.Collections;
public class GameLogic : MonoBehaviour
{
    [SerializeField] float cooldown = 2;

    private string[] color_set = { "green", "yellow", "blue", "red" };
    private List<string> colors = new List<string>();
    private List<string> random_colors = new List<string>();
    private GameState gameState = GameState.start;
    

    public void HandleClick(string name)
    {

        colors.Add(name);

        Debug.Log(colors.Count);

        
    }
    private void Update()
    {
        



        
    }
    IEnumerator ChangeColor(List<string> colors) 
    {


        gameState = GameState.showColor;
        foreach (string color in colors) 
        {



            Debug.Log("color");

            GameObject button = GameObject.Find(color);

            button.GetComponent<Mouse>().ColorChange();

            yield return new WaitForSeconds(cooldown);

            

        }
        gameState = GameState.waitColor;

       
    }

    private void GenerateColor() 
    {
        gameState = GameState.genColor;

        int random = Random.Range(0, color_set.Length);

        random_colors.Add(color_set[random]);


    }

    public void HandleStart() 
    {

        if (gameState == GameState.showColor || gameState == GameState.genColor) 
        {
            return;
        }

        GenerateColor();

        StartCoroutine(ChangeColor(random_colors));



    }

}
enum GameState {waitColor, showColor, start, genColor}