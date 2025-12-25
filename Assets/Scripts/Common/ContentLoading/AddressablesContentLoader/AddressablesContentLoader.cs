using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace ContentLoading
{
    public class AddressablesContentLoader : IContentLoader
    {
        private readonly Dictionary<AssetReference, AsyncOperationHandle> cache = new();
        
        public void Preload(AssetReference path)
        {
            if (cache.ContainsKey(path))
            {
                return;
            }
            
            var handle = Addressables.LoadAssetAsync<Object>(path);
            cache.Add(path, handle);
        }

        public async UniTask<T> Load<T>(AssetReference assetRef)
        {
            if (cache.TryGetValue(assetRef, out var loadingHandle))
            {
                await loadingHandle.Task.AsUniTask();

                if (loadingHandle.Status == AsyncOperationStatus.Failed)
                {
                    cache.Remove(assetRef);
                    throw new LoadingFailedException(assetRef.SubObjectName);
                }
                
                return (T)loadingHandle.Result;
            }
            
            var handle = Addressables.LoadAssetAsync<GameObject>(assetRef);
            cache.Add(assetRef, handle);

            await handle.Task.AsUniTask();

            return handle.Result.GetComponent<T>();
        }

        public async UniTask<SceneInstance> LoadScene(AssetReference assetRef, LoadSceneMode mode = LoadSceneMode.Single, 
            bool activateOnLoad = true, int priority = 100, SceneReleaseMode sceneReleaseMode = SceneReleaseMode.ReleaseSceneWhenSceneUnloaded)
        {
            if (cache.TryGetValue(assetRef, out var loadingHandle))
            {
                await loadingHandle.Task.AsUniTask();

                if (loadingHandle.Status == AsyncOperationStatus.Failed)
                {
                    cache.Remove(assetRef);
                    throw new LoadingFailedException(assetRef.SubObjectName);
                }

                return (SceneInstance)loadingHandle.Result;
            }

            var handle = Addressables.LoadSceneAsync(assetRef, mode, activateOnLoad, priority, sceneReleaseMode);
            cache.Add(assetRef, handle);

            await handle.Task.AsUniTask();

            return handle.Result;
        }

        public void Release(AssetReference path)
        {
            if (!cache.TryGetValue(path, out var handle))
            {
                return;
            }
            
            handle.Release();
            cache.Remove(path);
        }
    }
}