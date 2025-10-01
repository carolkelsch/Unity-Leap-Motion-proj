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

    // Start is called before the first frame update
    void Start()
    {
        Ball = GetComponent<Rigidbody>();
        movement = new Vector3(0f, 0f, 0f);
        tip_pos = new Vector3(0f, 0f, 0f);
    }

    // FixedUpdate is called once per frame
    void FixedUpdate()
    {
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
        Vector3 diff = tip_pos - Ball.position;
        Ball.AddForce(diff * speed);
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
                Debug.Log("We found a <left> hand !");
            }
            else {
                tip_pos = hand.GetFinger(Finger.FingerType.INDEX).TipPosition;
                Debug.Log(tip_pos);
                Debug.Log("We found a <right> hand !");
            }
        }

        //Use a helpful utility function to get the first hand that matches the Chirality
        Hand _leftHand = frame.GetHand(Chirality.Left);
        Hand _rightHand = frame.GetHand(Chirality.Right);
        }
}
