using UnityEngine;
using Treshhold.DataStrucures;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Collections.Generic;


namespace Treshhold.DesignPatterns
{
    public class SimpleCompositeFSM : MonoBehaviour
    {
        private CompositeFSM _rootFSM = new CompositeFSM();

        private float _timer = 0f;

        class SimpleState : FSM_State
        {
            private string _name = "";
            private float _timer = 0f;
            private float _timeOut = 2f;

            public SimpleState(string name)
            {
                _name = name;
                AddExitGuard("TimeOut", () => { return _timer > _timeOut; });
            }
            public override void Enter()
            {
                Debug.Log("Entered state " + _name);
            }
            public override void Tick(in float deltaTime)
            {
                _timer += deltaTime;
                Debug.Log("Ticking state " + _name);
            }
            public override void Exit()
            {
                _timer = 0f;
                Debug.Log("Exiting state " + _name);
            }
        }


        private void Awake()
        {

            _rootFSM.Add(new ComponentFSM(new FSM(new SimpleState("A"))));
            _rootFSM.Add(new ComponentFSM(new FSM(new SimpleState("B"))));
            _rootFSM.Add(new ComponentFSM(new FSM(new List<FSM_State> { new SimpleState("C1"), new SimpleState("C2") })));

            //Setup atomic fsm transitions first
            //Transition A -> Abort
            _rootFSM[0].Name.AddTransition(0, -2, _rootFSM[0].Name[0].GetExitGuard("TimeOut"), FSMTransitionType.PRIORITY);

            //Transition B -> Abort
            _rootFSM[1].Name.AddTransition(0, -2, _rootFSM[1].Name[0].GetExitGuard("TimeOut"), FSMTransitionType.PRIORITY);

            //Transition C1 -> Abort
            _rootFSM[2].Name.AddTransition(0, -2, _rootFSM[2].Name[0].GetExitGuard("TimeOut"), FSMTransitionType.PRIORITY);

            //Transition C2 -> Abort
            _rootFSM[2].Name.AddTransition(1, -2, _rootFSM[2].Name[1].GetExitGuard("TimeOut"), FSMTransitionType.PRIORITY);


            //Setup Parent transitions

            //Transition A -> B
            (_rootFSM[0] as ComponentFSM).AddTransition(1, _rootFSM[0].Name[0].GetExitGuard("TimeOut"));

            //Transition B -> A
            (_rootFSM[1] as ComponentFSM).AddTransition(0, _rootFSM[1].Name[0].GetExitGuard("TimeOut"));

            //Transition A -> C
            (_rootFSM[0] as ComponentFSM).AddTransition(2, () => { return _rootFSM[0].Name[0].GetExitGuard("TimeOut").Invoke() && _timer > 5.1f; });

            //Transition C -> A
            (_rootFSM[2] as ComponentFSM).AddTransition(0, () => { return _rootFSM[2].Name[0].GetExitGuard("TimeOut").Invoke() || _rootFSM[2].Name[1].GetExitGuard("TimeOut").Invoke(); });

            
        }
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {
            _timer += Time.deltaTime;
        }
    }
}
