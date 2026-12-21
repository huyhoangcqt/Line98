using UnityEngine;
using System.Collections.Generic;

namespace YellowCat.Services
{
    public class FloatingTextMgr : MonoBehaviour, IFloatingTextMgr
    {
        //Singleton: Ensure only one instance of FloatingTextMgr exists at any time
        private static FloatingTextMgr mInstance;

        public static FloatingTextMgr Instance
        {
            get
            {
                if (mInstance == null)
                {
                    mInstance = FindObjectOfType<FloatingTextMgr>();
                }
                if (mInstance == null)
                {
                    GameObject prefab = Resources.Load<GameObject>("FloatingTextMgr");
                    if (prefab != null)
                    {
                        mInstance = Instantiate(prefab).GetComponent<FloatingTextMgr>();
                        if (mInstance == null)
                        {
                            mInstance = prefab.AddComponent<FloatingTextMgr>();
                        }
                    }
                    else
                    {
                        mInstance = new GameObject("FloatingTextMgr").AddComponent<FloatingTextMgr>();
                    }
                }
                return mInstance;
            }
        }

        //Fields
        [SerializeField] private Canvas mCanvas;
        [SerializeField] private FTPool mPool;
        [SerializeField] private FTConfig mConfig;

        private void Awake()
        {
            if (mInstance != null && mInstance != this)
            {
                Destroy(gameObject);
                return;
            }
            mInstance = this;
            _SetupReferences();
            _SetupCamera();
        }

        private void OnDestroy()
        {
            if (mInstance == this)
            {
                mInstance = null;
            }
        }

        private void OnEnable()
        {
            if (mCanvas != null)
            {
                mCanvas.worldCamera = Camera.main;
            }
        }

        private void _SetupReferences()
        {
            if (mCanvas == null)
            {
                mCanvas = GetComponentInChildren<Canvas>(true);
            }
            if (mPool == null)
            {
                mPool = GetComponentInChildren<FTPool>(true);
                if (mPool == null)
                {
                    GameObject poolObject = new GameObject("FloatingTextPools");
                    poolObject.transform.SetParent(transform, false);
                    mPool = poolObject.AddComponent<FTPool>();
                }
            }
            if (mConfig == null)
            {
                mConfig = Resources.Load<FTConfig>("FTConfig_Default");
            }

            if (mConfig == null)
            {
                Debug.LogError($"[FTConfig] - FTConfig_Default could not be loaded.");
            }

            Transform poolRoot = mPool.transform;
            if (transform.Find("pools") != null)
            {
                poolRoot = transform.Find("pools");
            }
            mPool.Initialize(poolRoot);
            _SetupCamera();
        }

        private void _SetupCamera()
        {
            if (Camera.main != null)
            {
                if (mCanvas == null)
                {
                    mCanvas = GetComponentInChildren<Canvas>(true);
                }
                if (mCanvas != null)
                {
                    mCanvas.worldCamera = Camera.main;
                }
            }
        }

        public void ShowEffectText(EnumFTType type, Vector3 position)
        {
            Spawn(type, position, null);
        }

        public void ShowDamageText(EnumFTType type, Vector3 position, float damage)
        {
            Spawn(type, position, Mathf.RoundToInt(damage).ToString());
        }

        public void ShowHealText(EnumFTType type, Vector3 position, float heal)
        {
            Spawn(type, position, "+" + Mathf.RoundToInt(heal).ToString());
        }

        private void Spawn(EnumFTType type, Vector3 position, string text)
        {
            if (mConfig == null || mPool == null)
            {
                return;
            }

            FTResource? resource = null;
            if (mConfig.resources != null)
            {
                for (int i = 0; i < mConfig.resources.Count; i++)
                {
                    if (mConfig.resources[i].type == type)
                    {
                        resource = mConfig.resources[i];
                        break;
                    }
                }
            }

            if (!resource.HasValue || resource.Value.prefab == null)
            {
                Debug.LogError($"[FTConfig] No prefab is configured for floating text type '{type}'.");
                return;
            }

            Transform parent = mCanvas != null ? mCanvas.transform : transform;
            GameObject instance = mPool.GetFromPool(resource.Value.prefab, parent);
            if (instance == null)
            {
                return;
            }

            instance.transform.SetPositionAndRotation(position, Quaternion.identity);
            PooledFloatingText floatingText = instance.GetComponent<PooledFloatingText>();
            if (floatingText == null)
            {
                floatingText = instance.AddComponent<PooledFloatingText>();
            }
            floatingText.Play(mPool, text, mConfig.lifetime, mConfig.riseSpeed);
        }
    }
}
