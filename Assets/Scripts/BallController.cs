using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallController : MonoBehaviour
{
    private AudioSource _audioSource;
    public GameManager Manager;
    public SceneController SceneController;
    private Rigidbody2D _rb;
    public float ballVelocity = 10f;
    public float new_ballVelocity;
    public float velocityMulty = 0;
    public float timeAlive = 0f;
    float _lastHorizontalDirection = 1f;
    // Start is called before the first frame update
    void Start()
    {
        _rb = this.gameObject.GetComponent<Rigidbody2D>();
        _audioSource = this.gameObject.GetComponent<AudioSource>();
        LaunchBall(0);
    }

  
    // Update is called once per frame
    void Update()
    {
       
        if (timeAlive > 3f && velocityMulty < 3f)
        {
            velocityMulty += 0.1f;
            ballVelocity+=2;
            timeAlive = 0f;
        }
        else
        {
            timeAlive += Time.deltaTime;
        }

        //if (velocityMulty > 1.5)
        {
             // ballVelocity*velocityMulty = new_ballVelocity;
        }

    }
    void FixedUpdate()
    {
        if (_rb.velocity.magnitude > ballVelocity)
        {
            _rb.velocity = _rb.velocity.normalized * ballVelocity;
        }

        if (Mathf.Abs(_rb.velocity.x) >= ballVelocity * 0.3f)
        {
            _lastHorizontalDirection = Mathf.Sign(_rb.velocity.x);
        }
        else
        {
            float yDirection = Mathf.Sign(_rb.velocity.y);

            if (yDirection == 0f)
            {
                yDirection = 1f;
            }

            float minX = 0.3f;
            float y = Mathf.Sqrt(1f - minX * minX);

            _rb.velocity = new Vector2(
                _lastHorizontalDirection * minX,
                yDirection * y
            ) * ballVelocity;
        }
    }
    void LaunchBall(int dir)
    {
        transform.position = new Vector3(0, 0, 0);
        velocityMulty = 0f;
        timeAlive = 0f;

        bool isRight = false;

        if (dir == 0)
        {
            if (Random.value > 0.5f)
            {
                isRight = true;
            }
        }
        else if (dir == 1)
        {
            isRight = true;
        }



        if (Random.value > 0.5f)
        {
            isRight = true;
        }

        float xVelocity = -1;
        if (isRight == true)
        {
            xVelocity = 1;
        }
        float yVelocity = Random.Range(-1f, 1f);
        _rb.velocity = new Vector2(xVelocity * ballVelocity, yVelocity * ballVelocity);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Wall_R"))
        {
            Manager.p1++;
            Manager.UpdatePointsText();
            if (Manager.p1 == 5)
            {
                SceneController.StartGame();
            }
            else
            {
                LaunchBall(-1);
            }


        }
        _audioSource.pitch = Random.Range(0.6f, 1.4f);
        _audioSource.Play();

        if (collision.gameObject.CompareTag("Wall_L"))
        {
            Manager.p2++;
            Manager.UpdatePointsText();
            if (Manager.p2 == 5)
            {
                SceneController.StartGame();
            }
            else
            {
                LaunchBall(1);
            }
            
        }

    }
}
