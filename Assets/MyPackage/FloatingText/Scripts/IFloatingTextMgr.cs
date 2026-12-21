
using UnityEngine;

public interface IFloatingTextMgr
{
    public void ShowEffectText(EnumFTType type, Vector3 position);
    public void ShowDamageText(EnumFTType type, Vector3 position, float damage);
    public void ShowHealText(EnumFTType type, Vector3 position, float heal);
}