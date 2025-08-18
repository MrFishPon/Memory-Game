using UnityEngine;
using System.Collections.Generic;
using System.Collections;
public class GameLogic : MonoBehaviour
{
    [SerializeField] float cooldown = 2;

    private string[] color_set = { "green", "yelow", "blue", "red" };
    private List<string> colors = new List<string>();
    private List<string> random_colors = new List<string>();
    private GameState gameState = GameState.start;
    private int countColor = 1;
    
    public void HandleClick(string name)
    {

        colors.Add(name);

        Debug.Log(colors.Count);

        
    }
    private void Update()
    {
        switch (gameState)
        {

            case GameState.genColor:
                for (int i = 0; i < countColor; i++)
                {

                    int random = Random.Range(0, color_set.Length);

                    random_colors.Add(color_set[random]);

                }
                countColor++;
                gameState = GameState.showColor;
                StartCoroutine(ChangeColor(random_colors));
                break;
            case GameState.showColor:
                break;



        }
    }
    IEnumerator ChangeColor(List<string> colors) 
    {



        foreach (string color in colors) 
        {

            Debug.Log("color");

            GameObject button = GameObject.Find(color);

            button.GetComponent<Mouse>().ColorChange();

            yield return new WaitForSeconds(cooldown);

            


        }

       
    
    }



    public void HandleStart() 
    {


        gameState = GameState.genColor;
        
        Debug.Log("start");
        
       
    }

}
enum GameState {waitColor, showColor, start, genColor}