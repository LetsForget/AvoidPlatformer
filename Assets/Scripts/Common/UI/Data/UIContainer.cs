using UnityEngine;

namespace UI
{
    public class UIContainer : MonoBehaviour
    {
        [field: SerializeField] public FrameHolder OverlayGroup { get; private set; }
        [field: SerializeField] public FrameHolder ScreenGroup { get; private set;}
        [field: SerializeField] public FrameHolder WindowGroup { get; private set; }
        [field: SerializeField] public FrameHolder PopupGroup { get; private set; }
    }
}