using RainingPug.Movement.GroundCheck;
using RainingPug.Movement.StateMachine;
using UnityEngine;
using Zenject;

namespace RainingPug.Movement
{
    public class MovementInstaller : MonoInstaller
    {
        [SerializeField] private LayerMask groundLayer;

        public override void InstallBindings()
        {
            Container.BindInterfacesAndSelfTo<SphereCastGroundChecker>().FromNew().AsSingle().WithArguments(groundLayer);
            Container.BindInterfacesAndSelfTo<PhysMovementStateMachine>().FromNew().AsSingle();
            Container.BindInterfacesAndSelfTo<PhysicMovement>().FromNew().AsSingle();
        }
    }
}