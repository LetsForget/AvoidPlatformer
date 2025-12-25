using Cysharp.Threading.Tasks;
using UnityEngine;

namespace UI
{
    [RequireComponent(typeof(Canvas))]
    public abstract class Frame : MonoBehaviour
    {
        [field: SerializeField] public FrameKey Key { get; private set; }
        [field: SerializeField] public Canvas Canvas { get; private set; }

        public virtual void Initialize() { }
        
        public virtual UniTask Show()
        {
            Canvas.gameObject.SetActive(true);
            return UniTask.CompletedTask;
        }

        public virtual UniTask Hide()
        {
            Canvas.gameObject.SetActive(false);
            return UniTask.CompletedTask;
        }
    }
}