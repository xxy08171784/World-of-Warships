using UnityEngine;
using TMPro;

public class ClueView3D : MonoBehaviour
{
    [SerializeField] private TextMeshPro textMesh;
    [SerializeField] private Color normalColor = Color.black;    
    [SerializeField] private Color completedColor = Color.green; 
    private int targetCount;

    public void Init(int target)
    {
        targetCount = target;
        textMesh.text = target.ToString();
        SetCompleted(false); // 默认初始化为黑色
    }

    public void SetCompleted(bool isCompleted)
    {
        textMesh.color = isCompleted ? completedColor : normalColor;
    }
}