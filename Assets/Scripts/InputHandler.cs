using UnityEngine;
using System.Linq;
using System.Collections.Generic;


public class InputHandler : MonoBehaviour
{
      private bool _isReplaying;
    private bool _isRecording = false;

    private float _recordingTime;
    private float _replayTime;
    private BikeController _bikeController;
    // private Command _buttonA, _buttonD, _buttonW;

    private Invoker _invoker;

    private Command _turnLeft;
    private Command _turnRight;

    void Start()
    {
        _bikeController = FindObjectOfType<BikeController>();
        _invoker = gameObject.AddComponent<Invoker>();

        _turnLeft = new TurnLeft(_bikeController);
        _turnRight = new TurnRight(_bikeController);
    }

    void Update()
    {

        if (Input.GetKeyUp(KeyCode.A))
        {
            _invoker.invoke(_turnLeft);
            if (_isRecording)
            {
                _invoker.addCommand(_turnLeft);
            }
            
        }

        if (Input.GetKeyUp(KeyCode.D))
        {
            _invoker.invoke(_turnRight);
            if (_isRecording)
            {
                 _invoker.addCommand(_turnRight);
            }
            
        } 

    }

    void OnGUI()
    {
        if (GUILayout.Button("Start Recording"))
        {
            _invoker.setRecording(true);
            _isRecording = true;
            Debug.Log("Recording now");
        }

        if (GUILayout.Button("Stop Recording"))
        {
            Debug.Log("Stopped recording");
            _isRecording = false;
            _invoker.setRecording(false);
        }

        if (!_isRecording)
        {
            if (GUILayout.Button("Start Replay"))
            {
                _bikeController.ResetPosition();
                _isRecording = false;
                _isReplaying = true;
                _invoker.Replay();
            }
        }
    }
}
