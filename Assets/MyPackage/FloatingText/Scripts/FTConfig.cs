using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "FTConfig", menuName = "FloatingText/FTConfig")]
public class FTConfig : ScriptableObject
{
    public List<FTResource> resources;
    [Min(0.1f)] public float lifetime = 1f;
    [Min(0f)] public float riseSpeed = 1f;
}

[System.Serializable]
public struct FTResource
{
    public EnumFTType type;
    public GameObject prefab;
}
