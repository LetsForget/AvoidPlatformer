using System;
using Common.Inputs;
using Common.Inputs.Data;
using UnityEngine;

namespace RainingPug.Services
{
    [CreateAssetMenu(menuName = "RainingPug/InputConfig", fileName = "InputConfig")]
    public class RPInputConfig : ScriptableObjectInputConfig<RainingPugCommands>
    {
        private void OnValidate()
        {
            foreach (RainingPugCommands commandType in Enum.GetValues(typeof(RainingPugCommands)))
            {
                if (keys.Contains(commandType))
                {
                    continue;
                }
                
                keys.Add(commandType);
                values.Add(new KeyCommand());
            }
        }
    }
}