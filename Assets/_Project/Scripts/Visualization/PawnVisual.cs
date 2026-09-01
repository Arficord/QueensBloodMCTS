using UnityEngine;

public class PawnVisual : MonoBehaviour
{
    [SerializeField] private MeshRenderer meshRenderer;

    public void ShowHide(bool flag)
    {
        gameObject.SetActive(flag);
    }

    public void SetColor(Color color)
    {
        meshRenderer.material.color = color;
    }
}
