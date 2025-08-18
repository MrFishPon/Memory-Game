using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Mouse : MonoBehaviour
{
    [SerializeField] Color32 color;

    [SerializeField] float cooldown;//skoka cekund â îïùåì proølo

    [SerializeField] GameLogic gameLogic;

    private Color32 defaultColor;//prosto color32



    private float timer = 0;//ckoka cekund proslo
    private void OnMouseDown()
    {

        gameLogic.HandleClick(gameObject.name);

        ColorChange();
       
    }

    private void Start()
    {
        
        defaultColor = GetComponent<SpriteRenderer>().color;

    }

    private void Update()
    {

        if (timer > 0)
        {

            timer -= Time.deltaTime;
            

        }
        else 
        {

            GetComponent<SpriteRenderer>().color = defaultColor;

        
        }
       

    }
    public void ColorChange() 
    {


        GetComponent<SpriteRenderer>().color = color;

        timer = cooldown;


    }


}