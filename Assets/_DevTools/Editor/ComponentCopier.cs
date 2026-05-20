using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.Linq;

// 存储用户勾选的组件信息
public static class ComponentCopyData
{
    public static List<Component> SelectedComponents = new List<Component>();
    public static GameObject SourceObject; // 源物体（用于获取组件上下文）
}

// 复制组件的弹窗窗口
public class ComponentSelectionWindow : EditorWindow
{
    private Vector2 scrollPos;
    private List<Component> allComponents = new List<Component>();
    private bool[] isSelected; // 记录每个组件是否被勾选

    // 打开窗口并初始化数据
    public static void ShowWindow(GameObject source)
    {
        ComponentCopyData.SourceObject = source;
        var window = GetWindow<ComponentSelectionWindow>("选择要复制的组件");
        window.minSize = new Vector2(300, 400);
        window.InitComponents();
    }

    // 初始化源物体的所有组件（排除Transform，因为每个物体必须有且唯一）
    private void InitComponents()
    {
        allComponents.Clear();
        // 获取源物体的所有组件，排除Transform和Transform的子类（如RectTransform）
        var components = ComponentCopyData.SourceObject.GetComponents<Component>()
            .Where(c => c != null && c.GetType() != typeof(Transform) && !c.GetType().IsSubclassOf(typeof(Transform)))
            .ToList();
        allComponents.AddRange(components);
        // 初始化勾选状态（默认全不选）
        isSelected = new bool[allComponents.Count];
    }

    private void OnGUI()
    {
        GUILayout.Label("请勾选需要复制的组件：", EditorStyles.boldLabel);
        GUILayout.Space(10);

        // 全选/取消全选按钮
        GUILayout.BeginHorizontal();
        if (GUILayout.Button("全选"))
        {
            for (int i = 0; i < isSelected.Length; i++)
                isSelected[i] = true;
        }
        if (GUILayout.Button("取消全选"))
        {
            for (int i = 0; i < isSelected.Length; i++)
                isSelected[i] = false;
        }
        GUILayout.EndHorizontal();
        GUILayout.Space(10);

        // 滚动列表显示组件
        scrollPos = EditorGUILayout.BeginScrollView(scrollPos);
        for (int i = 0; i < allComponents.Count; i++)
        {
            var component = allComponents[i];
            if (component == null) continue;
            // 显示组件类型名称（如"Outline"、"Shadow"）
            isSelected[i] = EditorGUILayout.ToggleLeft(
                component.GetType().Name, 
                isSelected[i]
            );
        }
        EditorGUILayout.EndScrollView();

        GUILayout.Space(20);

        // 确认按钮：保存勾选的组件
        if (GUILayout.Button("确认复制选中的组件", GUILayout.Height(30)))
        {
            ComponentCopyData.SelectedComponents.Clear();
            // 收集所有勾选的组件
            for (int i = 0; i < allComponents.Count; i++)
            {
                if (isSelected[i])
                    ComponentCopyData.SelectedComponents.Add(allComponents[i]);
            }
            Close(); // 关闭窗口
        }
    }
}

// 右键菜单扩展
public static class ComponentCopyPasteMenu
{
    // 右键菜单：复制多个组件（路径"GameObject/"确保显示在右键菜单中）
    [MenuItem("GameObject/复制多个组件", false, 10)]
    static void CopyMultipleComponents()
    {
        // 检查是否选中了单个物体（源物体）
        if (Selection.gameObjects.Length != 1)
        {
            EditorUtility.DisplayDialog("提示", "请先选中一个带有组件的物体！", "确定");
            return;
        }
        GameObject source = Selection.gameObjects[0];
        ComponentSelectionWindow.ShowWindow(source); // 打开勾选弹窗
    }

    // 右键菜单：粘贴选中的组件（支持多个目标物体）
    [MenuItem("GameObject/粘贴选中的组件", false, 11)]
    static void PasteSelectedComponents()
    {
        // 检查是否有选中的组件
        if (ComponentCopyData.SelectedComponents.Count == 0)
        {
            EditorUtility.DisplayDialog("提示", "请先复制需要粘贴的组件！", "确定");
            return;
        }
        // 检查是否选中了目标物体
        if (Selection.gameObjects.Length == 0)
        {
            EditorUtility.DisplayDialog("提示", "请选中一个或多个目标物体！", "确定");
            return;
        }

        // 遍历所有目标物体，逐个粘贴组件
        foreach (var target in Selection.gameObjects)
        {
            PasteComponentsToTarget(target);
        }
    }

    // 向单个目标物体粘贴组件
    static void PasteComponentsToTarget(GameObject target)
    {
        foreach (var sourceComponent in ComponentCopyData.SelectedComponents)
        {
            if (sourceComponent == null) continue;

            System.Type componentType = sourceComponent.GetType();
            // 检查目标物体是否已有该组件
            Component existingComponent = target.GetComponent(componentType);

            if (existingComponent != null)
            {
                // 若已有组件，则粘贴值（覆盖现有属性）
                UnityEditorInternal.ComponentUtility.CopyComponent(sourceComponent);
                UnityEditorInternal.ComponentUtility.PasteComponentValues(existingComponent);
            }
            else
            {
                // 若没有组件，则创建新组件并粘贴属性
                UnityEditorInternal.ComponentUtility.CopyComponent(sourceComponent);
                UnityEditorInternal.ComponentUtility.PasteComponentAsNew(target);
            }
        }
        // 刷新编辑器显示
        EditorUtility.SetDirty(target);
    }

    // 控制菜单是否可用（例如：未选中物体时"粘贴"不可用）
    [MenuItem("GameObject/粘贴选中的组件", true)]
    static bool ValidatePaste()
    {
        return Selection.gameObjects.Length > 0; // 选中物体时才可用
    }

    [MenuItem("GameObject/复制多个组件", true)]
    static bool ValidateCopy()
    {
        return Selection.gameObjects.Length == 1; // 仅选中单个物体时可用
    }
}