using Cysharp.Threading.Tasks;
using DG.Tweening;
using UI;
using UnityEngine;
using UnityEngine.UI;

namespace RainingPug.UI
{
    public class IntroFrame : Frame<RPFrameKey>
    {
        [SerializeField] private Image introPicture;

        public override async UniTask Show()
        {
            await base.Show();
            
            await UniTask.SwitchToMainThread();
            var sequence = DOTween.Sequence();
            
            sequence.Append(introPicture.DOFade(1, 0.5f));
            sequence.AppendInterval(0.5f);
            sequence.Append(introPicture.DOFade(0, 0.5f));

            await sequence.AsyncWaitForCompletion().AsUniTask();
        }
    }
}