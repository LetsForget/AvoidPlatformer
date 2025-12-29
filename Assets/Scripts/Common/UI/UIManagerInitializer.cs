using System;
using System.Collections.Generic;
using ContentLoading;
using Cysharp.Threading.Tasks;
using Object = UnityEngine.Object;

namespace UI
{
    public class UIManagerInitializer<FrameKey> where FrameKey : Enum
    {
        private readonly Action<Frame<FrameKey>> frameAddAction;
        
        private FrameHolder<FrameKey> currentFrameHolder;
        private UIData currentFrameData;
        
        public UIManagerInitializer()
        {
            frameAddAction = AddFrame;
        }
        
        public async UniTask Initialize(UIConfig config, Dictionary<FrameType, FrameHolder<FrameKey>> frameHolders, IContentLoader loader)
        {
            var tasks = new List<UniTask>();
            
            for (var i = 0; i < config.FrameHolderDatas.Length; i++)
            {
                var frameHolderData = config.FrameHolderDatas[i];
                
                currentFrameHolder = frameHolders[frameHolderData.type];
                
                for (var j = 0; j < frameHolderData.frames.Length; j++)
                {
                    currentFrameData = frameHolderData.frames[j];
                    
                    var task = loader.Load<Frame<FrameKey>>(currentFrameData.data)
                        .ContinueWith(frameAddAction);
                    
                    tasks.Add(task);
                }
            }
            
            await UniTask.WhenAll(tasks);
        }

        private void AddFrame(Frame<FrameKey> frameOriginal)
        {
            var frame = Object.Instantiate(frameOriginal);
            frame.Initialize();
            
            currentFrameHolder.AddFrame(frame);
        }
    }
}