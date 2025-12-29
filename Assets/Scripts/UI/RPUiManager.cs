using ContentLoading;

namespace UI
{
    public class RPUiManager : UIManager<RPFrameKey>
    {
        public RPUiManager(UIContainer container, UIConfig config, IContentLoader loader) : base(container, config, loader)
        { }
    }
}