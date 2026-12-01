using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public bool useArrowKeys = false;
    public float TopHeight;
    public float BottomHeight;   
    public bool Player2IA = false;
    public GameObject ball;
    public float IAFollowTolerance = 0.5f;
    void Update()
    {
        if (Player2IA == false)
        {
            movePaddle();
        }
        else
        {
           movePaddleIA();
        }


    }
    
    
    void movePaddle()
    {

        this.gameObject.transform.position = new Vector3(transform.position.x, limitsPaddle(), transform.position.z);
    }
    void movePaddleIA()
    {
        int direccion = 0;
        float diferencia = ball.transform.position.y - transform.position.y;
        if (diferencia > IAFollowTolerance)
        {
            direccion = 1;
        }
        else if (diferencia < IAFollowTolerance)
        {
            direccion = -1;
        }
        
        float nuevaY = transform.position.y + (direccion * moveSpeed * Time.deltaTime);

        if (nuevaY > TopHeight)
        {
            nuevaY = TopHeight;
        }
        if (nuevaY < BottomHeight)
        {
            nuevaY = BottomHeight;
        }
        transform.position = new Vector3(transform.position.x, nuevaY ,transform.position.z);
    }
    float limitsPaddle() 
    {
        float nuevaY = this.transform.position.y + (paddleDirection() * moveSpeed * Time.deltaTime);
        if (nuevaY > TopHeight)
        {
            nuevaY = TopHeight;
        }
        if (nuevaY < BottomHeight)
        {
            nuevaY = BottomHeight;
        }
        return nuevaY;  
    }
    //Player detector and controls
    float paddleDirection()
    {
        float direccion = 0f;
        if (useArrowKeys == false)
        {
            if (Input.GetKey(KeyCode.S))
            {
                direccion = -1f;
            }
            if (Input.GetKey(KeyCode.W))
            {
                direccion = 1f;
            }
        }
        else
        {
            if (Input.GetKey(KeyCode.UpArrow))
            {
                direccion = 1f;
            }
            if (Input.GetKey(KeyCode.DownArrow))
            {
                direccion = -1f;
            }
        }
       return direccion;
    }
}
