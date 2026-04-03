using System.Collections.ObjectModel;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WorkflowApp.Models;

namespace WorkflowApp.ViewModels
{
    /// <summary>
    /// 工作流编辑器视图模型
    /// </summary>
    /// <remarks>
    /// 负责工作流编辑器的业务逻辑，包括节点管理、连接管理等
    /// </remarks>
    public partial class WorkflowEditorViewModel : ViewModelBase
    {
        /// <summary>
        /// 工作流对象
        /// </summary>
        [ObservableProperty]
        private Workflow _workflow = new Workflow { Name = "示例工作流" };

        /// <summary>
        /// 工作流节点集合
        /// </summary>
        [ObservableProperty]
        private ObservableCollection<WorkflowNode> _nodes = new ObservableCollection<WorkflowNode>();

        /// <summary>
        /// 工作流连接集合
        /// </summary>
        [ObservableProperty]
        private ObservableCollection<WorkflowConnection> _connections = new ObservableCollection<WorkflowConnection>();

        /// <summary>
        /// 当前选中的节点
        /// </summary>
        [ObservableProperty]
        private WorkflowNode _selectedNode;

        /// <summary>
        /// 构造函数
        /// </summary>
        public WorkflowEditorViewModel()
        {
            // 初始化示例数据
            InitializeSampleData();
        }

        /// <summary>
        /// 初始化示例数据
        /// </summary>
        private void InitializeSampleData()
        {
            // 创建示例节点
            var node1 = new WorkflowNode
            {
                Id = "1",
                Type = "Start",
                Title = "开始",
                Position = new Avalonia.Point(100, 100),
                Outputs = { "Output1" }
            };

            var node2 = new WorkflowNode
            {
                Id = "2",
                Type = "Task",
                Title = "任务1",
                Position = new Avalonia.Point(300, 100),
                Inputs = { "Input1" },
                Outputs = { "Output1" }
            };

            var node3 = new WorkflowNode
            {
                Id = "3",
                Type = "Task",
                Title = "任务2",
                Position = new Avalonia.Point(500, 100),
                Inputs = { "Input1" },
                Outputs = { "Output1" }
            };

            var node4 = new WorkflowNode
            {
                Id = "4",
                Type = "End",
                Title = "结束",
                Position = new Avalonia.Point(700, 100),
                Inputs = { "Input1" }
            };

            // 添加节点到集合
            Nodes.Add(node1);
            Nodes.Add(node2);
            Nodes.Add(node3);
            Nodes.Add(node4);

            // 创建示例连接
            var connection1 = new WorkflowConnection
            {
                Id = "1",
                SourceNodeId = "1",
                SourceOutputId = "Output1",
                TargetNodeId = "2",
                TargetInputId = "Input1"
            };

            var connection2 = new WorkflowConnection
            {
                Id = "2",
                SourceNodeId = "2",
                SourceOutputId = "Output1",
                TargetNodeId = "3",
                TargetInputId = "Input1"
            };

            var connection3 = new WorkflowConnection
            {
                Id = "3",
                SourceNodeId = "3",
                SourceOutputId = "Output1",
                TargetNodeId = "4",
                TargetInputId = "Input1"
            };

            // 添加连接到集合
            Connections.Add(connection1);
            Connections.Add(connection2);
            Connections.Add(connection3);

            // 更新工作流
            Workflow.Nodes = Nodes.ToList();
            Workflow.Connections = Connections.ToList();
        }

        /// <summary>
        /// 添加节点
        /// </summary>
        /// <param name="type">节点类型</param>
        /// <param name="title">节点标题</param>
        /// <param name="position">节点位置</param>
        public void AddNode(string type, string title, Avalonia.Point position)
        {
            var node = new WorkflowNode
            {
                Id = (Nodes.Count + 1).ToString(),
                Type = type,
                Title = title,
                Position = position
            };

            // 根据节点类型设置输入输出
            if (type == "Start")
            {
                node.Outputs.Add("Output1");
            }
            else if (type == "End")
            {
                node.Inputs.Add("Input1");
            }
            else
            {
                node.Inputs.Add("Input1");
                node.Outputs.Add("Output1");
            }

            Nodes.Add(node);
            Workflow.Nodes = Nodes.ToList();
        }

        /// <summary>
        /// 添加连接
        /// </summary>
        /// <param name="sourceNodeId">源节点ID</param>
        /// <param name="sourceOutputId">源节点输出端口ID</param>
        /// <param name="targetNodeId">目标节点ID</param>
        /// <param name="targetInputId">目标节点输入端口ID</param>
        public void AddConnection(string sourceNodeId, string sourceOutputId, string targetNodeId, string targetInputId)
        {
            var connection = new WorkflowConnection
            {
                Id = (Connections.Count + 1).ToString(),
                SourceNodeId = sourceNodeId,
                SourceOutputId = sourceOutputId,
                TargetNodeId = targetNodeId,
                TargetInputId = targetInputId
            };

            Connections.Add(connection);
            Workflow.Connections = Connections.ToList();
        }

        /// <summary>
        /// 移除节点
        /// </summary>
        /// <param name="node">要移除的节点</param>
        public void RemoveNode(WorkflowNode node)
        {
            // 移除相关连接
            var connectionsToRemove = Connections.Where(c => c.SourceNodeId == node.Id || c.TargetNodeId == node.Id).ToList();
            foreach (var connection in connectionsToRemove)
            {
                Connections.Remove(connection);
            }

            // 移除节点
            Nodes.Remove(node);
            Workflow.Nodes = Nodes.ToList();
            Workflow.Connections = Connections.ToList();
        }

        /// <summary>
        /// 移除连接
        /// </summary>
        /// <param name="connection">要移除的连接</param>
        public void RemoveConnection(WorkflowConnection connection)
        {
            Connections.Remove(connection);
            Workflow.Connections = Connections.ToList();
        }

        /// <summary>
        /// 添加开始节点
        /// </summary>
        [RelayCommand]
        private void AddStartNode()
        {
            AddNode("Start", "开始", new Avalonia.Point(100, 100));
        }

        /// <summary>
        /// 添加任务节点
        /// </summary>
        [RelayCommand]
        private void AddTaskNode()
        {
            AddNode("Task", "任务", new Avalonia.Point(200, 200));
        }

        /// <summary>
        /// 添加结束节点
        /// </summary>
        [RelayCommand]
        private void AddEndNode()
        {
            AddNode("End", "结束", new Avalonia.Point(300, 300));
        }

        /// <summary>
        /// 删除选中节点
        /// </summary>
        [RelayCommand]
        private void DeleteSelected()
        {
            if (SelectedNode != null)
            {
                RemoveNode(SelectedNode);
                SelectedNode = null;
            }
        }
    }
}
