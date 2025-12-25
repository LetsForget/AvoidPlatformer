using Cysharp.Threading.Tasks;

namespace UI
{
    public interface IUIManager
    {
        UniTask Initialize();

        void ShowFrameGroup(FrameType frameType);

        void HideFrameGroup(FrameType frameType);

        UniTask<Frame> ShowFrame(FrameType frameType, FrameKey frameKey);

        UniTask HideFrame(FrameType frameType);
    }
}