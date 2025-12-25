using Cysharp.Threading.Tasks;
using UnityEditor;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

namespace ContentLoading
{
    public interface IContentLoader
    {
        void Preload(AssetReference assetReference);

        UniTask<T> Load<T>(AssetReference assetRef);
        
        UniTask<SceneInstance> LoadScene(AssetReference assetRef, LoadSceneMode mode = LoadSceneMode.Single, bool activateOnLoad = true, int priority = 100,
            SceneReleaseMode sceneReleaseMode = SceneReleaseMode.ReleaseSceneWhenSceneUnloaded);
        
        void Release(AssetReference assetReference);
    }
}