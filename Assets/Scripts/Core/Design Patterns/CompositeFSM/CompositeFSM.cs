using UnityEngine;
using UnityEngine.Events;
using System.Collections;
using System.Collections.Generic;
using Treshhold.DataStrucures;
using System;
using UnityEngine.InputSystem;
using UnityEngine.Animations;


namespace Treshhold.DesignPatterns
{

    public enum CompositeFSMState { IDLE, RUNNING, ABORTED };


    public class Transition
    {
        // target state
        public int state = -1;
        // condition before transition can be taken
        public Func<bool> guard = null;

        //weight only for random transitions
        public Func<float> weight = null;

        public static float GetDefaultWeight() => 0;

    }


    [Serializable]
    //Represents a composite fsm node that can contains leaf FSMs or other CompositeFSMs as children
    public class CompositeFSM : Composite<FSM>, IEnumerable<IComponent<FSM>>
    {
        private CompositeFSMState _state = CompositeFSMState.IDLE;
        public CompositeFSMState State => _state;

        public event Action<int, int> onTransition = null;

        private List<Transition> _transitions = new List<Transition>();
        public List<Transition> Transitions => _transitions;

        private int _currentStateIndex = 0;

        public event Action<CompositeFSM> _onFinished;

        #region Constructors
        //Default constructor takes no value
        public CompositeFSM() : base()
        {
            Parent = null;
        }

        //constructor for single child composite
        public CompositeFSM(IComponent<FSM> child) : base()
        {
            Parent = null;
            Add(child);
            child.Parent = this;

            if (child is ComponentFSM)
                (child as ComponentFSM)._onFinished += OnChildFSMAborted;
            else
                (child as CompositeFSM)._onFinished += OnChildFSMAborted;

        }

        private void OnChildFSMAborted(IComponent<FSM> child)
        {
            var nextFSMToExecute = GetAvailableExit(child);    
        }

        private int GetAvailableExit(IComponent<FSM> child)
        {
            return 0;
        }

        //constructor for multiple children
        public CompositeFSM(List<IComponent<FSM>> children)
        {
            foreach (var child in children)
            {
                Add(child);
                child.Parent = this;
            }
        }
        #endregion

        #region IEnumerator Implementation
        public IEnumerator<IComponent<FSM>> GetEnumerator()
        {
            foreach (var i in list)
            {
                yield return i;
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
        #endregion

        public void AddTransition(int newState, Func<bool> exitGuard = null, Func<float> w = null)
        {

            if (w == null) { w = Transition.GetDefaultWeight; }

            _transitions.Add(new Transition
            {
                state = newState,
                guard = exitGuard,
                weight = w
            });
        }


        public override void Update(in float dt)
        {

            list[_currentStateIndex].Update(in dt);
            Debug.Log("CURRENT STATE INDEX = " + _currentStateIndex);

        }

        private void HandleFSMAborted(IComponent<FSM> fsm)
        {
            _onFinished?.Invoke(this);
        }
    }

    public class ComponentFSM : Component<FSM>
    {
        private List<Transition> _transitions = new List<Transition>();
        public List<Transition> Transitions => _transitions;
        public event Action<int, int> onTransition = null;

        public event Action<ComponentFSM> _onFinished;


        public ComponentFSM(FSM fsm) : base(fsm)
        {
            Name._onFinished += HandleFSMAborted;
        }

        private void HandleFSMAborted(FSM fsm)
        {
            _onFinished?.Invoke(this);
        }

        public void AddTransition(int newState, Func<bool> exitGuard = null, Func<float> w = null)
        {

            if (w == null) { w = Transition.GetDefaultWeight; }

            _transitions.Add(new Transition
            {
                state = newState,
                guard = exitGuard,
                weight = w
            });
        }
        
        public override void Update(in float dt)
        {
            Name.Tick(Time.deltaTime);
        }

    }
    
}