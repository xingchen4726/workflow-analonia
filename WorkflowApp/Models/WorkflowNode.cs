using Avalonia;
using System.Collections.Generic;

namespace WorkflowApp.Models
{
    /// <summary>
    /// 工作流节点模型
    /// </summary>
    /// <remarks>
    /// 表示工作流中的一个节点，包含节点的基本信息和状态
    /// </remarks>
    public class WorkflowNode
    {
        /// <summary>
        /// 节点唯一标识符
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 节点类型
        /// </summary>
        /// <example>Start, Task, End</example>
        public string Type { get; set; }

        /// <summary>
        /// 节点显示标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 节点在画布上的位置
        /// </summary>
        public Point Position { get; set; }

        /// <summary>
        /// 节点宽度
        /// </summary>
        public double Width { get; set; } = 120;

        /// <summary>
        /// 节点高度
        /// </summary>
        public double Height { get; set; } = 80;

        /// <summary>
        /// 节点输入端口列表
        /// </summary>
        public List<string> Inputs { get; set; } = new List<string>();

        /// <summary>
        /// 节点输出端口列表
        /// </summary>
        public List<string> Outputs { get; set; } = new List<string>();
    }
}
