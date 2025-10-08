using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Leap;

public class BallControl : MonoBehaviour
{
    Rigidbody Ball;
    float speed = 2.0f;
    Vector3 movement;
    public LeapProvider leapProvider;
    Vector3 tip_pos;
    float tolerance = 5f;
    bool handDetected = false;
    bool ballGrabbed = false;

    Vector3 pinch_pos;

    // Start is called before the first frame update
    void Start()
    {
        Ball = GetComponent<Rigidbody>();
        movement = new Vector3(0f, 0f, 0f);
        tip_pos = new Vector3(0f, 0f, 0f);
        pinch_pos = Vector3.zero;
    }

    // FixedUpdate is called once per frame
    void FixedUpdate()
    {
        movement = Vector3.zero;

        if (Input.GetKey("up"))
        {
            print("up arrow key is held down");
            movement = Vector3.forward;
        }

        if (Input.GetKey("down"))
        {
            print("down arrow key is held down");
            movement = Vector3.back;
        }

        if (Input.GetKey("left"))
        {
            print("left arrow key is held down");
            movement = Vector3.left;
        }

        if (Input.GetKey("right"))
        {
            print("right arrow key is held down");
            movement = Vector3.right;
        }
        if (handDetected == true)
        {
            handDetected = false;
            Vector3 diff = tip_pos - Ball.position;
            Ball.AddForce(diff * speed);
        }
        if (ballGrabbed == true)
        {
            Ball.position = pinch_pos;
        }
        //Ball.AddForce(movement * speed);
    }

    private void OnEnable()
    {
        leapProvider.OnUpdateFrame += OnUpdateFrame;
    }
    private void OnDisable()
    {
        leapProvider.OnUpdateFrame -= OnUpdateFrame;
    }

    void OnUpdateFrame(Frame frame)
    {
        //Get a list of all the hands in the frame and loop through
        //to find the first hand that matches the Chirality
        foreach (var hand in frame.Hands)
        {
            if (hand.IsLeft)
            {
                if (hand.PinchStrength > 0.8)
                {
                    Debug.Log("Left hand is pinching!");
                    pinch_pos = hand.GetPinchPosition();
                    Debug.Log(pinch_pos);
                    Debug.Log(Ball.position);
                    float dist = Vector3.Distance(pinch_pos, Ball.position);
                    if (dist < tolerance)
                    {
                        ballGrabbed = true;
                        Debug.Log("pinching is POSSIBLE!");
                    }
                }
                else
                {
                    ballGrabbed = false;
                }
                // Debug.Log("We found a <left> hand !");
            }
            else
            {
                handDetected = true;
                tip_pos = hand.GetFinger(Finger.FingerType.INDEX).TipPosition;
                Debug.Log(tip_pos);
                Debug.Log("We found a <right> hand !");
            }
        }
    }
}
