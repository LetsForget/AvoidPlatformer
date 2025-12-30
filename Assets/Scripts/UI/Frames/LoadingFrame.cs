using Cysharp.Threading.Tasks;
using DG.Tweening;
using UI;
using UnityEngine;
using UnityEngine.UI;

namespace RainingPug.UI
{
    public class LoadingFrame : Frame<RPFrameKey>
    {
        [SerializeField] private Image fadePicture;

        public override async UniTask Show()
        {
            await base.Show();
            
            await UniTask.SwitchToMainThread();
            var sequence = DOTween.Sequence();
            
            sequence.Append(fadePicture.DOFade(1, 0.5f));

            await sequence.AsyncWaitForCompletion().AsUniTask();
        }

        public override async UniTask Hide()
        {
            await UniTask.SwitchToMainThread();
            var sequence = DOTween.Sequence();
            
            sequence.Append(fadePicture.DOFade(0, 0.5f));

            await sequence.AsyncWaitForCompletion().AsUniTask();
            await base.Hide();
        }
    }
}