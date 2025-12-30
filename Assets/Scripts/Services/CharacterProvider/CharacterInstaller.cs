using UnityEngine;
using Zenject;
using CharacterInfo = RainingPug.Character.Data.CharacterInfo;

namespace RainingPug.Character
{
    public class CharacterInstaller : MonoInstaller
    {
        [SerializeField] private CharacterInfo characterInfo;

        public override void InstallBindings()
        {
            Container.BindInterfacesAndSelfTo<SingleCharacterProvider>().AsSingle().WithArguments(characterInfo);
        }
    }
}