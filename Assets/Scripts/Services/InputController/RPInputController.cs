using Common.Inputs;

namespace RainingPug.Services
{
    public class RPInputController : StandaloneInputController<RainingPugCommands>
    {
        public RPInputController(IInputConfig<RainingPugCommands> config) : base(config)
        {
            
        }
    }
}