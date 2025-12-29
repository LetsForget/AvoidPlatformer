using System;
using System.Collections.Generic;
using Common;
using Common.StateMachine;
using RainingPug.Movement.StateMachine.States;

namespace RainingPug.Movement.StateMachine
{
    public class PhysMovementStateMachine : StateMachine<MovementStateType, PhysMovementState>
    {
        public PhysMovementStateMachine(ICommonFactory factory)
        {
            var movingState = factory.FromNew<MovingState>();
            var flyingState = factory.FromNew<FlyingState>();
            var crouchState = factory.FromNew<CrouchState>();
            
            states = new Dictionary<MovementStateType, PhysMovementState>
            {
                { MovementStateType.Moving, movingState },
                { MovementStateType.Flying, flyingState },
                { MovementStateType.Crouching, crouchState }
            };
            
            InitializeStates();
        }

        public void SetMovable(IMovable movable)
        {
            foreach (var state in states)
            {
                state.Value.SetIMovable(movable);
            }
        }
    }
}