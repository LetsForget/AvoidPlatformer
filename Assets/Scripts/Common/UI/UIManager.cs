using System.Collections.Generic;
using ContentLoading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace UI
{
    public class UIManager : IUIManager
    {
        private readonly Dictionary<FrameType, FrameHolder> frameHolders;

        private readonly UIManagerInitializer uiManagerInitializer;
        private readonly UIContainer container;
        private readonly UIConfig config;
        
        private readonly IContentLoader loader;
        
        public UIManager(UIContainer container, UIConfig config, IContentLoader loader)
        {
            this.container = Object.Instantiate(container);
            this.config = config;
            this.loader = loader;
            
            frameHolders = new Dictionary<FrameType, FrameHolder>(4)
            {
                { FrameType.Screen, this.container.ScreenGroup },
                { FrameType.Window , this.container.WindowGroup},
                { FrameType.Popup , this.container.PopupGroup},
                { FrameType.Overlay , this.container.OverlayGroup}
            };

            foreach (var frameHolder in frameHolders.Values)
            {
                frameHolder.Initialize(config);
            }

            uiManagerInitializer = new UIManagerInitializer();
        }

        public async UniTask Initialize()
        {
            await uiManagerInitializer.Initialize(config, frameHolders, loader);
        }
        
        public void ShowFrameGroup(FrameType frameType)
        {
            if (!frameHolders.TryGetValue(frameType, out var frameHolder))
            {
                throw new UINotFondException();
            }

            frameHolder.Show();
        }

        public void HideFrameGroup(FrameType frameType)
        {
            if (!frameHolders.TryGetValue(frameType, out var frameHolder))
            {
                throw new UINotFondException();
            }
            
            frameHolder.Hide();
        }

        public async UniTask<Frame> ShowFrame(FrameType frameType, FrameKey frameKey)
        {
            if (!frameHolders.TryGetValue(frameType, out var frameHolder))
            {
                throw new UINotFondException();
            }
            
            var result = await frameHolder.ShowFrame(frameKey);
            return result;  
        }

        public async UniTask HideFrame(FrameType frameType)
        {
            if (!frameHolders.TryGetValue(frameType, out var frameHolder))
            {
                throw new UINotFondException();
            }
            
            await frameHolder.HideFrame();
        }
    }
}