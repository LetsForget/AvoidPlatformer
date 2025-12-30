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
        
        public UniTask Preload(AssetReference assetRef)
        {
            if (cache.ContainsKey(assetRef))
            {
                return UniTask.CompletedTask;
            }
            
            var handle = Addressables.LoadAssetAsync<Object>(assetRef);
            cache.Add(assetRef, handle);

            return handle.ToUniTask();
        }

        public async UniTask Preload(IEnumerable<AssetReference> assetRefs)
        {
            foreach (var content in assetRefs)
            {
                await Preload(content);
            }
        }
        
        public async UniTask<T> Load<T>(AssetReference assetRef)
        {
            var cached = await CheckCache<T>(assetRef);

            if (cached.wasInCache)
            {
                return cached.result;
            }
            
            var handle = Addressables.LoadAssetAsync<T>(assetRef);
            cache.Add(assetRef, handle);

            await handle.Task.AsUniTask();
            return handle.Result;
        }
        
        public async UniTask<T> LoadComponent<T>(AssetReference assetRef)
        {
            var cached = await CheckCache<T>(assetRef);

            if (cached.wasInCache)
            {
                return cached.result;
            }
            
            var handle = Addressables.LoadAssetAsync<GameObject>(assetRef);
            cache.Add(assetRef, handle);

            await handle.Task.AsUniTask();
            return handle.Result.GetComponent<T>();
        }
        
        public async UniTask<SceneInstance> LoadScene(AssetReference assetRef, LoadSceneMode mode = LoadSceneMode.Single, 
            bool activateOnLoad = true, int priority = 100, SceneReleaseMode sceneReleaseMode = SceneReleaseMode.ReleaseSceneWhenSceneUnloaded)
        {
            var cached = await CheckCache<SceneInstance>(assetRef);

            if (cached.wasInCache)
            {
                return cached.result;
            }
            
            var handle = Addressables.LoadSceneAsync(assetRef, mode, activateOnLoad, priority, sceneReleaseMode);
            cache.Add(assetRef, handle);

            await handle.Task.AsUniTask();

            return handle.Result;
        }

        private async UniTask<CacheCheckResult<T>> CheckCache<T>(AssetReference assetRef)
        {
            if (cache.TryGetValue(assetRef, out var loadingHandle))
            {
                await loadingHandle.Task.AsUniTask();

                if (loadingHandle.Status == AsyncOperationStatus.Failed)
                {
                    cache.Remove(assetRef);
                    throw new LoadingFailedException(assetRef.SubObjectName);
                }

                return new CacheCheckResult<T>((T)loadingHandle.Result, true);
            }

            return new CacheCheckResult<T>(default, false);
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
        
        public struct CacheCheckResult<T>
        {
            public T result;
            public bool wasInCache;

            public CacheCheckResult(T result, bool wasInCache)
            {
                this.result = result;
                this.wasInCache = wasInCache;
            }
        }
    }
}