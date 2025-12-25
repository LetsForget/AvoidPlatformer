using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace UI
{
    [RequireComponent(typeof(CanvasGroup))]
    public class FrameHolder : MonoBehaviour
    {
        [SerializeField] private CanvasGroup group;
        
        private UIConfig config;
        private Dictionary<FrameKey, Frame> frames;

        private Frame currentFrame;
        
        public void Initialize(UIConfig config)
        {
            this.config = config;
            
            frames = new Dictionary<FrameKey, Frame>();
        }
        
        public void Show()
        {
            group.DOFade(1, config.ShowGroupTime);
        }

        public void Hide()
        {
            group.DOFade(0, config.HideGroupTime);
        }


        public void AddFrame(Frame frame)
        {
            if (!frames.TryAdd(frame.Key, frame))
            {
                return;
            }

            frame.transform.SetParent(group.transform, false);
            frame.Hide();
        }

        public bool TryRemoveFrame(FrameKey key, out Frame frame)
        {
            var result = frames.TryGetValue(key, out frame);

            if (result)
            {
                frames.Remove(key);
            }
            
            return result;
        }

        public async UniTask<Frame> ShowFrame(FrameKey key)
        {
            if (!frames.TryGetValue(key, out var frame))
            {
                throw new UINotFondException();
            }
            
            await frame.Show();
            currentFrame = frame;
            
            return currentFrame;
        }

        public async UniTask HideFrame()
        {
            if (!currentFrame)
            {
                return;
            }
            
            await currentFrame.Hide();
        }
    }
}