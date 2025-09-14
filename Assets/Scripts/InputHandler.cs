using UnityEngine;
using System.Linq;
using System.Collections.Generic;

namespace Chapter.Command
{
    public class InputHandler : MonoBehaviour
    {
        // private Invoker _invoker;
        private bool _isReplaying;
        private bool _isRecording = false;
        private BikeController _bikeController;
        // private Command _buttonA, _buttonD, _buttonW;
        private SortedList<float, BikeController.Direction> _recordedCommands = 
            new SortedList<float, BikeController.Direction>();
        private float _recordingTime;
        private float _replayTime;

        void Start()
        {
            _bikeController = FindObjectOfType<BikeController>();
        }

        void Update()
        {

            if (Input.GetKeyUp(KeyCode.A))
            {
                _bikeController.Turn(BikeController.Direction.Left);
    
                if (_isRecording)
                {
                    _recordedCommands.Add(_recordingTime, BikeController.Direction.Left); 
                }
                
            }

            if (Input.GetKeyUp(KeyCode.D))
            {
                _bikeController.Turn(BikeController.Direction.Right);
                if (_isRecording)
                {
                    _recordedCommands.Add(_recordingTime, BikeController.Direction.Right); 
                }
               
            } 

        }

        void FixedUpdate()
        {
            if (_isRecording)
            {
                _recordingTime += Time.fixedDeltaTime;
                Debug.Log(_recordingTime);
            } 


            if (_isReplaying)
            {
                _replayTime += Time.fixedDeltaTime;

                if (_recordedCommands.Any()) 
                {
                    if (Mathf.Approximately(_replayTime, _recordedCommands.Keys[0])) {

                        Debug.Log("Replay Time: " + _replayTime);
                        Debug.Log("Replay Command: " + _recordedCommands.Values[0]);

                        if (_recordedCommands.Values[0] == BikeController.Direction.Left)
                        {
                            _bikeController.Turn(BikeController.Direction.Left);
                        }

                        if (_recordedCommands.Values[0] == BikeController.Direction.Right)
                        {
                            _bikeController.Turn(BikeController.Direction.Right);
                        }
                        
                        
                        // _recordedCommands.Values[0].Execute();
                        _recordedCommands.RemoveAt(0);
                    }
                }
                else
                {
                    _isReplaying = false;
                }
            }               
        }

        public void Replay()
        {
            _replayTime = 0.0f;
            _isReplaying = true;
            
            if (_recordedCommands.Count <= 0)
                Debug.LogError("No commands to replay!");
        }
        
        void OnGUI()
        {
            if (GUILayout.Button("Start Recording"))
            {
                _isRecording = true;
                Debug.Log("Recording now");
            }

            if (GUILayout.Button("Stop Recording"))
            {
                Debug.Log("Stopped recording");
                _isRecording = false;
            }

            if (!_isRecording)
            {
                if (GUILayout.Button("Start Replay"))
                {
                    _bikeController.ResetPosition();
                    _isRecording = false;
                    _isReplaying = true;
                    Replay();
                }
            }
        }
    }
}