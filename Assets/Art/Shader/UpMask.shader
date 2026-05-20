Shader "UI/UpMask"
{
    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "RenderType"="Transparent"
            "IgnoreProjector"="True"
        }

        Pass
        {
            // ===== 模板缓冲设置 =====
            Stencil
            {
                Ref 1              // 向模板缓冲写入的值
                Comp Always        // 永远通过模板测试
                Pass Replace       // 用 Ref 的值替换当前模板值
            }

            ColorMask 0           // 不向颜色缓冲写任何内容（自身不可见）
            ZWrite Off            // UI 不写深度
        }
    }
}
