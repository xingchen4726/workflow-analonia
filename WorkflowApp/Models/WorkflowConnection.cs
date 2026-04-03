namespace WorkflowApp.Models
{
    /// <summary>
    /// 工作流连接模型
    /// </summary>
    /// <remarks>
    /// 表示工作流中两个节点之间的连接
    /// </remarks>
    public class WorkflowConnection
    {
        /// <summary>
        /// 连接唯一标识符
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 源节点标识符
        /// </summary>
        public string SourceNodeId { get; set; }

        /// <summary>
        /// 源节点输出端口标识符
        /// </summary>
        public string SourceOutputId { get; set; }

        /// <summary>
        /// 目标节点标识符
        /// </summary>
        public string TargetNodeId { get; set; }

        /// <summary>
        /// 目标节点输入端口标识符
        /// </summary>
        public string TargetInputId { get; set; }
    }
}
