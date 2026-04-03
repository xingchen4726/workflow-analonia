using System.Collections.Generic;

namespace WorkflowApp.Models
{
    /// <summary>
    /// 工作流模型
    /// </summary>
    /// <remarks>
    /// 表示整个工作流，包含所有节点和连接
    /// </remarks>
    public class Workflow
    {
        /// <summary>
        /// 工作流名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 工作流节点列表
        /// </summary>
        public List<WorkflowNode> Nodes { get; set; } = new List<WorkflowNode>();

        /// <summary>
        /// 工作流连接列表
        /// </summary>
        public List<WorkflowConnection> Connections { get; set; } = new List<WorkflowConnection>();
    }
}
